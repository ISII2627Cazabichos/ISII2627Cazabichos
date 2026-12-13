using AppForSEII.API.Controllers;
using AppForSEII.API.DTOs;
using AppForSEII.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace AppForSEII.UT.PiezasController_test
{
    public class GetPiezasParaEncargar_test : AppForSEII4SqliteUT
    {
        private const string MensajeNotFound =
            "No se detectó material disponible para imprimir piezas o no hay resultados con los filtros proporcionados.";

        public GetPiezasParaEncargar_test()
        {
            // Materiales
            var materiales = new List<Material>()
            {
                new Material { Id = 1, Nombre = "PLA",  PrecioPorGramo = 0.05m, StockGramos = 1000 },
                new Material { Id = 2, Nombre = "ABS",  PrecioPorGramo = 0.08m, StockGramos = 1000 },
                // stock insuficiente para cualquier pieza (peso 100)
                new Material { Id = 3, Nombre = "PETG", PrecioPorGramo = 0.03m, StockGramos = 2 }
            };

            // Piezas
            var piezas = new List<Pieza3D>()
            {
                new Pieza3D { Id = 1, Nombre = "Adorno",      Peso = 100, Categoria = CategoriaPieza.Decoracion },
                new Pieza3D { Id = 2, Nombre = "Miniatura",   Peso = 50,  Categoria = CategoriaPieza.MiniaturasYMaquetas },
                new Pieza3D { Id = 3, Nombre = "Repuesto",    Peso = 200, Categoria = CategoriaPieza.Repuestos },
                // no tiene materiales válidos, no debe devolverse
                new Pieza3D { Id = 4, Nombre = "SinMaterial", Peso = 100, Categoria = CategoriaPieza.HerramientasYAccesorios },
                // su único material (PETG) no tiene stock suficiente, no debe devolverse
                new Pieza3D { Id = 5, Nombre = "SinStock",    Peso = 100, Categoria = CategoriaPieza.Decoracion }
            };

            // Materiales válidos de cada pieza
            var piezaMateriales = new List<PiezaMaterial>()
            {
                // Adorno: PLA (más barato) y ABS
                new PiezaMaterial { PiezaId = 1, MaterialId = 1, Pieza = piezas[0], Material = materiales[0] },
                new PiezaMaterial { PiezaId = 1, MaterialId = 2, Pieza = piezas[0], Material = materiales[1] },
                new PiezaMaterial { PiezaId = 2, MaterialId = 1, Pieza = piezas[1], Material = materiales[0] },
                new PiezaMaterial { PiezaId = 3, MaterialId = 1, Pieza = piezas[2], Material = materiales[0] },
                new PiezaMaterial { PiezaId = 5, MaterialId = 3, Pieza = piezas[4], Material = materiales[2] }
            };

            _context.AddRange(materiales);
            _context.AddRange(piezas);
            _context.AddRange(piezaMateriales);
            _context.SaveChanges();
        }

        public static IEnumerable<object?[]> TestCasesFor_GetPiezasParaEncargar_OK()
        {
            // id, nombre, categoría, peso, id material por defecto, material por defecto,
            // precio unitario, materiales válidos (más barato primero)
            var piezaDTOs = new List<Pieza3dParaEncargarDTO>()
            {
                // Adorno admite PLA y ABS: por defecto el más barato (PLA)
                new Pieza3dParaEncargarDTO(1, "Adorno", "Decoracion", 100, 1, "PLA", 5.00m,
                    new List<MaterialOpcionDTO>
                    {
                        new MaterialOpcionDTO(1, "PLA", 5.00m),
                        new MaterialOpcionDTO(2, "ABS", 8.00m)
                    }),
                new Pieza3dParaEncargarDTO(2, "Miniatura", "MiniaturasYMaquetas", 50, 1, "PLA", 2.50m,
                    new List<MaterialOpcionDTO>
                    {
                        new MaterialOpcionDTO(1, "PLA", 2.50m)
                    }),
                new Pieza3dParaEncargarDTO(3, "Repuesto", "Repuestos", 200, 1, "PLA", 10.00m,
                    new List<MaterialOpcionDTO>
                    {
                        new MaterialOpcionDTO(1, "PLA", 10.00m)
                    })
            };

            // sin filtros: las 3 piezas disponibles, ordenadas por nombre
            var piezaDTOsTC1 = new List<Pieza3dParaEncargarDTO>() { piezaDTOs[0], piezaDTOs[1], piezaDTOs[2] }
                .OrderBy(p => p.Nombre).ToList();

            // filtro por nombre
            var piezaDTOsTC2 = new List<Pieza3dParaEncargarDTO>() { piezaDTOs[0] };

            // filtro por categoría
            var piezaDTOsTC3 = new List<Pieza3dParaEncargarDTO>() { piezaDTOs[2] };

            var allTests = new List<object?[]>
            {                 // filtros a aplicar - piezas esperadas
                new object?[] { null,      null,         piezaDTOsTC1 },
                new object?[] { "Adorno",  null,         piezaDTOsTC2 },
                new object?[] { null,      "Repuestos",  piezaDTOsTC3 },
                new object?[] { "Adorno",  "Decoracion", piezaDTOsTC2 },
            };

            return allTests;
        }

        [Theory]
        [MemberData(nameof(TestCasesFor_GetPiezasParaEncargar_OK))]
        [Trait("Database", "WithoutFixture")]
        [Trait("LevelTesting", "Unit Testing")]
        public async Task GetPiezasParaEncargar_OK_test(string? filtroNombre, string? filtroCategoria,
            IList<Pieza3dParaEncargarDTO> expectedPiezas)
        {
            // Arrange
            var mock = new Mock<ILogger<Pieza3dController>>();
            ILogger<Pieza3dController> logger = mock.Object;
            var controller = new Pieza3dController(_context, logger);

            // Act
            var result = await controller.GetPiezasParaEncargar(filtroNombre, filtroCategoria);

            // Assert
            // comprobamos que la respuesta es OK
            var okResult = Assert.IsType<OkObjectResult>(result);
            // y obtenemos la lista de piezas
            var piezaDTOsActual = Assert.IsType<List<Pieza3dParaEncargarDTO>>(okResult.Value);
            Assert.Equal(expectedPiezas, piezaDTOsActual);
        }

        public static IEnumerable<object?[]> TestCasesFor_GetPiezasParaEncargar_NotFound()
        {
            var allTests = new List<object?[]>
            {            // filtros a aplicar
                new object?[] { "Inexistente",          null },   // nombre que no existe
                new object?[] { null, "CategoriaInexistente" },   // categoría que no existe
                new object?[] { "SinStock",             null },   // material sin stock suficiente
                new object?[] { "SinMaterial",          null },   // pieza sin materiales válidos
            };

            return allTests;
        }

        [Theory]
        [MemberData(nameof(TestCasesFor_GetPiezasParaEncargar_NotFound))]
        [Trait("Database", "WithoutFixture")]
        [Trait("LevelTesting", "Unit Testing")]
        public async Task GetPiezasParaEncargar_NotFound_test(string? filtroNombre, string? filtroCategoria)
        {
            // Arrange
            var mock = new Mock<ILogger<Pieza3dController>>();
            ILogger<Pieza3dController> logger = mock.Object;
            var controller = new Pieza3dController(_context, logger);

            // Act
            var result = await controller.GetPiezasParaEncargar(filtroNombre, filtroCategoria);

            // Assert
            // comprobamos que la respuesta es NotFound
            var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
            // y que el mensaje de error es el esperado
            Assert.Equal(MensajeNotFound, notFoundResult.Value);
        }
    }
}