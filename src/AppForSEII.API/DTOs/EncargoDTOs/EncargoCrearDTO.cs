
using System.ComponentModel.DataAnnotations;
using AppForSEII.API.Models;

namespace AppForSEII.API.DTOs.EncargoDTOs
{
    public class EncargoCrearDTO
    {
        [Required]
        public string ClienteId { get; set; } 

        [Required]
        [StringLength(50)]
        public string NombreCliente { get; set; } 

        [Required]
        [StringLength(50)]
        public string ApellidosCliente { get; set; } 

        [Required]
        [StringLength(200)]
        public string DireccionEnvio { get; set; } 

        [Required]
        [StringLength(20)]
        public string NumeroTelefono { get; set; } 

        [StringLength(1000)]
        public string? Descripcion { get; set; }

        [Required]
        public MetodoPago MetodoPago { get; set; }

        [Required]
        [MinLength(1)]
        public IList<LineaEncargoCrearDTO> LineasEncargo { get; set; }
            = new List<LineaEncargoCrearDTO>();


        public override bool Equals(object? obj)
        {
        return obj is EncargoCrearDTO dto &&
               ClienteId == dto.ClienteId &&
               NombreCliente == dto.NombreCliente &&
               ApellidosCliente == dto.ApellidosCliente &&
               DireccionEnvio == dto.DireccionEnvio &&
               NumeroTelefono == dto.NumeroTelefono &&
               Descripcion == dto.Descripcion &&
               MetodoPago == dto.MetodoPago &&
               LineasEncargo.SequenceEqual(dto.LineasEncargo);
        }

        public override int GetHashCode()
        {
        return HashCode.Combine(
            ClienteId, NombreCliente, ApellidosCliente,
            DireccionEnvio, NumeroTelefono, Descripcion, MetodoPago);
        }
    }

    public class LineaEncargoCrearDTO
    {
        [Range(1, int.MaxValue)]
        public int PiezaId { get; set; }

        [Range(1, int.MaxValue)]
        public int MaterialId { get; set; }

        [Range(1, int.MaxValue)]
        public int Cantidad { get; set; }
    }

}
