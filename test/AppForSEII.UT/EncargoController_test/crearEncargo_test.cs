
using AppForSEII.API.Controllers;
using AppForSEII.API.DTOs.EncargoDTOs;
using AppForSEII.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace AppForSEII.UT.EncargoController_test
{
    public class CrearEncargo_test : AppForSEII4SqliteUT
    {
        private const string _clienteId = "cliente1";
        private const string _nombreCliente = "Daniel";

        public CrearEncargo_test()
        {
            // Cliente
            var cliente = new Cliente(
                _clienteId,
                "Daniel",
                "Balan",
                "daniel");

            cliente.DireccionFacturacion = "Calle Mayor 1";

            // Materiales
            var pla = new Material
            {
                Id = 1,
                Nombre = "PLA",
                PrecioPorGramo = 0.05m,
                StockGramos = 1000
            };

            var abs = new Material
            {
                Id = 2,
                Nombre = "ABS",
                PrecioPorGramo = 0.08m,
                StockGramos = 1000
            };

            // Pieza
            var pieza = new Pieza3D
            {
                Id = 1,
                Nombre = "Adorno",
                Peso = 100,
                Categoria = CategoriaPieza.Decoracion
            };

            // Material válido para la pieza
            var piezaMaterial = new PiezaMaterial
            {
                PiezaId = 1,
                MaterialId = 1,
                Pieza = pieza,
                Material = pla
            };

            _context.Add(cliente);
            _context.Add(pla);
            _context.Add(abs);
            _context.Add(pieza);
            _context.Add(piezaMaterial);

            _context.SaveChanges();
        }

        private EncargoController CreateController()
        {
            return new EncargoController(
                _context,
                NullLogger<EncargoController>.Instance);
        }


        public static IEnumerable<object[]> CasosDePruebaPara_CrearEncargo_test()
        {
            var encargoClienteInexistente = new EncargoCrearDTO
            {
                ClienteId = "clienteFake",
                NombreCliente = _nombreCliente,
                LineasEncargo = new List<LineaEncargoCrearDTO>
                {
                    new LineaEncargoCrearDTO
                    {
                        PiezaId = 1,
                        MaterialId = 1,
                        Cantidad = 2
                    }
                }
            };

            var encargoPiezaInexistente = new EncargoCrearDTO
            {
                ClienteId = _clienteId,
                NombreCliente = _nombreCliente,
                LineasEncargo = new List<LineaEncargoCrearDTO>
                {
                    new LineaEncargoCrearDTO
                    {
                        PiezaId = 999,
                        MaterialId = 1,
                        Cantidad = 2
                    }
                }
            };

            var encargoMaterialInexistente = new EncargoCrearDTO
            {
                ClienteId = _clienteId,
                NombreCliente = _nombreCliente,
                LineasEncargo = new List<LineaEncargoCrearDTO>
                {
                    new LineaEncargoCrearDTO
                    {
                        PiezaId = 1,
                        MaterialId = 999,
                        Cantidad = 2
                    }
                }
            };

            var encargoMaterialNoValido = new EncargoCrearDTO
            {
                ClienteId = _clienteId,
                NombreCliente = _nombreCliente,
                LineasEncargo = new List<LineaEncargoCrearDTO>
                {
                    new LineaEncargoCrearDTO
                    {
                        PiezaId = 1,
                        MaterialId = 2,
                        Cantidad = 2
                    }
                }
            };

            // Examen Sprint 2

            var nombreNoValido = new EncargoCrearDTO
            {
                ClienteId = _clienteId,
                NombreCliente = "Daniel@gmail.com",
                LineasEncargo = new List<LineaEncargoCrearDTO>
                {
                    new LineaEncargoCrearDTO
                    {
                        PiezaId = 1,
                        MaterialId = 1,
                        Cantidad = 2
                    }
                }
            };


            return new List<object[]>
            {
                new object[]
                {
                    encargoClienteInexistente,
                    "El cliente indicado no existe.",
                    false
                },
                new object[]
                {
                    encargoPiezaInexistente,
                    "No existe la pieza con id 999.",
                    false
                },
                new object[]
                {
                    encargoMaterialInexistente,
                    "No existe el material con id 999.",
                    false
                },
                new object[]
                {
                    encargoMaterialNoValido,
                    "El material ABS no es válido para la pieza Adorno.",
                    true
                },

                // Examen Sprint 2

                new object[]
                {
                    nombreNoValido,
                    "¡Error! El nombre no puede ser un correo electronico",
                    true
                }
            };
        }

        [Theory]
        [MemberData(nameof(CasosDePruebaPara_CrearEncargo_test))]
        [Trait("Database", "WithoutFixture")]
        [Trait("LevelTesting", "Unit Testing")]
        public async Task CrearEncargo_Error_test(
            EncargoCrearDTO encargoDTO,
            string errorEsperado,
            bool esBadRequest)
        {
            // Arrange
            var controller = CreateController();

            // Act
            var result = await controller.CrearEncargo(encargoDTO);

            // Assert
            if (esBadRequest)
            {
                var badRequestResult =
                    Assert.IsType<BadRequestObjectResult>(result);

                Assert.Equal(errorEsperado, badRequestResult.Value);
            }
            else
            {
                var notFoundResult =
                    Assert.IsType<NotFoundObjectResult>(result);

                Assert.Equal(errorEsperado, notFoundResult.Value);
            }
        }

        
        [Fact]
        [Trait("Database", "WithoutFixture")]
        [Trait("LevelTesting", "Unit Testing")]
        public async Task CrearEncargo_Ok_test()
        {
            // Arrange
            var controller = CreateController();

            var encargoDTO = new EncargoCrearDTO
            {
                ClienteId = _clienteId,
                NombreCliente = "Daniel",
                ApellidosCliente = "Balan",
                DireccionEnvio = "Calle Mayor 1",
                NumeroTelefono = "600000000",
                Descripcion = "Encargo de prueba",
                MetodoPago = default,
                LineasEncargo = new List<LineaEncargoCrearDTO>
                {
                    new LineaEncargoCrearDTO
                    {
                        PiezaId = 1,
                        MaterialId = 1,
                        Cantidad = 2
                    }
                }
            };
    
            var expectedDTO = new EncargoDetalleDTO(
                1,
                DateTime.Now,
                "Daniel",
                "Balan",
                "Calle Mayor 1",
                "600000000",
                "Encargo de prueba",
                10m,
                default,
                new List<EncargoItemDTO>
                {
                    new EncargoItemDTO(
                        1,
                        1,
                        "Adorno",
                        "Decoracion",
                        100m,
                        1,
                        "PLA",
                        2,
                        5m,
                        10m
                    )
                }
            );

            // Act
            var result = await controller.CrearEncargo(encargoDTO);

            // Assert
            var createdResult = Assert.IsType<CreatedAtActionResult>(result);
            var actualDTO = Assert.IsType<EncargoDetalleDTO>(createdResult.Value);

            expectedDTO.FechaEncargo = actualDTO.FechaEncargo;

            Assert.Equal(expectedDTO, actualDTO);
        }
  
    }
}
