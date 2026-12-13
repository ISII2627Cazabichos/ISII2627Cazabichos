using System.ComponentModel.DataAnnotations;

namespace AppForSEII.API.DTOs
{
    /// <summary>
    /// Material válido (con stock suficiente) para imprimir una pieza, con el precio
    /// de UNA unidad de la pieza con ese material. Se usa en el flujo alternativo 7.3.
    /// </summary>
    public class MaterialOpcionDTO
    {
        public MaterialOpcionDTO() { }

        public MaterialOpcionDTO(int id, string nombre, decimal precioUnidad)
        {
            Id = id;
            Nombre = nombre;
            PrecioUnidad = precioUnidad;
        }

        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public decimal PrecioUnidad { get; set; }

        public override bool Equals(object? obj)
        {
            return obj is MaterialOpcionDTO dto &&
                   Id == dto.Id &&
                   Nombre == dto.Nombre &&
                   PrecioUnidad == dto.PrecioUnidad;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Id, Nombre, PrecioUnidad);
        }
    }

    public class Pieza3dParaEncargarDTO
    {
        public Pieza3dParaEncargarDTO() { }

        public Pieza3dParaEncargarDTO(
            int id,
            string nombre,
            string categoria,
            decimal peso,
            int materialPorDefectoId,
            string materialPorDefecto,
            decimal precioUnitario,
            List<MaterialOpcionDTO> materialesValidos)
        {
            Id = id;
            Nombre = nombre;
            Categoria = categoria;
            Peso = peso;
            MaterialPorDefectoId = materialPorDefectoId;
            MaterialPorDefecto = materialPorDefecto;
            PrecioUnitario = precioUnitario;
            MaterialesValidos = materialesValidos;
        }

        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;
        public decimal Peso { get; set; }

        // NUEVO: necesario para LineaEncargoCrearDTO.MaterialId
        public int MaterialPorDefectoId { get; set; }
        public string MaterialPorDefecto { get; set; } = string.Empty;
        public decimal PrecioUnitario { get; set; }

        // NUEVO: materiales válidos para la pieza (flujo alternativo 7.3)
        public List<MaterialOpcionDTO> MaterialesValidos { get; set; } = new();

        public override bool Equals(object? obj)
        {
            return obj is Pieza3dParaEncargarDTO dto &&
                   Id == dto.Id &&
                   Nombre == dto.Nombre &&
                   Categoria == dto.Categoria &&
                   Peso == dto.Peso &&
                   MaterialPorDefectoId == dto.MaterialPorDefectoId &&
                   MaterialPorDefecto == dto.MaterialPorDefecto &&
                   PrecioUnitario == dto.PrecioUnitario &&
                   MaterialesValidos.SequenceEqual(dto.MaterialesValidos);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Id, Nombre, Categoria, Peso, MaterialPorDefectoId,
                                    MaterialPorDefecto, PrecioUnitario, MaterialesValidos.Count);
        }
    }
}