
using AppForSEII.API.Data;
using AppForSEII.API.DTOs.EncargoDTOs;
using AppForSEII.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace AppForSEII.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EncargoController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<EncargoController> _logger;

        public EncargoController(
            ApplicationDbContext context,
            ILogger<EncargoController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        [Route("[action]/{id}")]
        [ProducesResponseType(typeof(EncargoDetalleDTO), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<ActionResult> GetEncargo(int id)
        {
            var encargo = await _context.EncargoImpresiones
                .Include(e => e.LineasEncargo)
                    .ThenInclude(l => l.Pieza)
                .Include(e => e.LineasEncargo)
                    .ThenInclude(l => l.MaterialSeleccionado)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (encargo == null)
            {
                _logger.LogInformation($"Encargo {id} no encontrado.");
                return NotFound();
            }

            var resultado = new EncargoDetalleDTO(encargo);

            return Ok(resultado);
        }

        [HttpPost]
        [Route("[action]")]
        // CAMBIO: el 201 ahora declara que devuelve el EncargoDetalleDTO
        // (así el cliente NSwag genera Task<EncargoDetalleDTO>)
        [ProducesResponseType(typeof(EncargoDetalleDTO), (int)HttpStatusCode.Created)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<ActionResult> CrearEncargo(
            [FromBody] EncargoCrearDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Comprobar que existe el cliente
            var cliente = await _context.Set<Cliente>()
                .FirstOrDefaultAsync(c => c.Id == dto.ClienteId);

            if (cliente == null)
            {
                _logger.LogInformation(
                    $"Cliente {dto.ClienteId} no encontrado.");

                return NotFound("El cliente indicado no existe.");
            }

            // Examen Sprint 2

            var nombreCliente = await _context.Set<Cliente>()
                .FirstOrDefaultAsync(nc => nc.Name == dto.NombreCliente);

            if (dto.NombreCliente.Contains("@"))
            {
                return BadRequest("¡Error! El nombre no puede ser un correo electronico");
            }


            // Crear el encargo
            var encargo = new EncargoImpresion
            {
                FechaEncargo = DateTime.Now,
                NombreCliente = dto.NombreCliente,
                ApellidosCliente = dto.ApellidosCliente,
                DireccionEnvio = dto.DireccionEnvio,
                NumeroTelefono = dto.NumeroTelefono,
                Descripcion = dto.Descripcion,
                MetodoPago = dto.MetodoPago,
                Cliente = cliente,
                PrecioTotal = 0
            };

            // Procesar las líneas del encargo
            foreach (var lineaDTO in dto.LineasEncargo)
            {
                var pieza = await _context.Set<Pieza3D>()
                    .FirstOrDefaultAsync(p => p.Id == lineaDTO.PiezaId);

                if (pieza == null)
                {
                    return NotFound(
                        $"No existe la pieza con id {lineaDTO.PiezaId}.");
                }

                var material = await _context.Set<Material>()
                    .FirstOrDefaultAsync(m => m.Id == lineaDTO.MaterialId);

                if (material == null)
                {
                    return NotFound(
                        $"No existe el material con id {lineaDTO.MaterialId}.");
                }

                // Comprobar que el material es válido para la pieza
                var materialValido = await _context.Set<PiezaMaterial>()
                    .AnyAsync(pm =>
                        pm.PiezaId == pieza.Id &&
                        pm.MaterialId == material.Id);

                if (!materialValido)
                {
                    return BadRequest(
                        $"El material {material.Nombre} no es válido para la pieza {pieza.Nombre}.");
                }

                // Comprobar que hay stock suficiente
                decimal stockNecesario = pieza.Peso * lineaDTO.Cantidad;

                if (lineaDTO.Cantidad <= 0 || material.StockGramos < stockNecesario)
                {
                    return BadRequest(
                        $"No hay material suficiente para imprimir {lineaDTO.Cantidad} unidades de {pieza.Nombre}.");
                }
                material.StockGramos -= stockNecesario;

                // Calcular precios
                decimal precioUnidad =
                    pieza.Peso * material.PrecioPorGramo;

                decimal subtotal =
                    precioUnidad * lineaDTO.Cantidad;

                var linea = new LineaEncargo
                {
                    Pieza = pieza,
                    PiezaId = pieza.Id,
                    MaterialSeleccionado = material,
                    MaterialSeleccionadoId = material.Id,
                    Cantidad = lineaDTO.Cantidad,
                    PrecioUnidad = precioUnidad,
                    Subtotal = subtotal,
                    EncargoImpresion = encargo
                };

                encargo.LineasEncargo.Add(linea);
                encargo.PrecioTotal += subtotal;
            }

            // Guardar el encargo
            _context.EncargoImpresiones.Add(encargo);
            await _context.SaveChangesAsync();

            _logger.LogInformation($"Encargo {encargo.Id} creado correctamente.");

            var encargoDetalleDTO = new EncargoDetalleDTO(encargo);

            return CreatedAtAction(
                nameof(GetEncargo),
                new { id = encargo.Id },
                encargoDetalleDTO
            );
        }
    }
}
  