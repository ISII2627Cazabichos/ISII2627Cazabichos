
using AppForSEII.API.Data;
using AppForSEII.API.DTOs;
using AppForSEII.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace AppForSEII.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Pieza3dController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<Pieza3dController> _logger;

        public Pieza3dController(
            ApplicationDbContext context,
            ILogger<Pieza3dController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        [Route("[action]")]
        [ProducesResponseType(typeof(IList<Pieza3dParaEncargarDTO>), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<ActionResult> GetPiezasParaEncargar(
            string? nombrePieza,
            string? categoriaPieza)
        {
            var piezasQuery = await _context.Set<Pieza3D>()
                .Include(p => p.MaterialesValidos)
                    .ThenInclude(pm => pm.Material)
                .Where(p =>
                    (nombrePieza == null || p.Nombre.Contains(nombrePieza)) &&
                    (categoriaPieza == null || p.Categoria.ToString().Equals(categoriaPieza)))
                .OrderBy(p => p.Nombre)
                .ToListAsync();

            var resultadoLista = new List<Pieza3dParaEncargarDTO>();

            foreach (var pieza in piezasQuery)
            {
                // Materiales válidos con stock suficiente, del más barato al más caro
                var opciones = pieza.MaterialesValidos
                    .Where(pm => pm.Material.StockGramos >= pieza.Peso)
                    .OrderBy(pm => pm.Material.PrecioPorGramo)
                    .Select(pm => new MaterialOpcionDTO(
                        pm.Material.Id,
                        pm.Material.Nombre,
                        pieza.Peso * pm.Material.PrecioPorGramo))
                    .ToList();

                if (opciones.Count == 0)
                {
                    _logger.LogWarning(
                        $"No valid material with sufficient stock for piece: {pieza.Nombre}");
                    continue;
                }

                // Flujo alternativo 2.1: material por defecto = el más económico disponible
                var porDefecto = opciones[0];

                resultadoLista.Add(new Pieza3dParaEncargarDTO(
                    pieza.Id,
                    pieza.Nombre,
                    pieza.Categoria.ToString(),
                    pieza.Peso,
                    porDefecto.Id,
                    porDefecto.Nombre,
                    porDefecto.PrecioUnidad,
                    opciones
                ));
            }

            if (resultadoLista.Count == 0)
            {
                _logger.LogInformation(
                    "No 3D pieces available with the specified criteria or stock.");

                return NotFound(
                    "No se detectó material disponible para imprimir piezas o no hay resultados con los filtros proporcionados.");
            }

            return Ok(resultadoLista);
        }
    }
}
