namespace AppForSEII.API.DTOs.ReservaDTOs;

public class ReservaItemDTO
{
    public ReservaItemDTO(
        int id,
        int impresoraId,
        string nombreImpresora,
        string modeloImpresora,
        string tipo,
        string descripcion,
        decimal precioKilovatioHora,
        decimal precioReserva,
        string tiempoReserva,
        decimal precioSubtotal)
    {
        Id = id;
        ImpresoraId = impresoraId;
        NombreImpresora = nombreImpresora;
        ModeloImpresora = modeloImpresora;
        Tipo = tipo;
        Descripcion = descripcion;
        PrecioKilovatioHora = precioKilovatioHora;
        PrecioReserva = precioReserva;
        TiempoReserva = tiempoReserva;
        PrecioSubtotal = precioSubtotal;
    }

    public int Id { get; set; }
    public int ImpresoraId { get; set; }
    public string NombreImpresora { get; set; }
    public string ModeloImpresora { get; set; }
    public string Tipo { get; set; }
    public string Descripcion { get; set; }
    public decimal PrecioKilovatioHora { get; set; }
    public decimal PrecioReserva { get; set; }
    public string TiempoReserva { get; set; }
    public decimal PrecioSubtotal { get; set; }

    public override bool Equals(object? obj)
    {
        return obj is ReservaItemDTO dto &&
               Id == dto.Id &&
               ImpresoraId == dto.ImpresoraId &&
               NombreImpresora == dto.NombreImpresora &&
               ModeloImpresora == dto.ModeloImpresora &&
               Tipo == dto.Tipo &&
               Descripcion == dto.Descripcion &&
               PrecioKilovatioHora == dto.PrecioKilovatioHora &&
               PrecioReserva == dto.PrecioReserva &&
               TiempoReserva == dto.TiempoReserva &&
               PrecioSubtotal == dto.PrecioSubtotal;
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(Id);
        hash.Add(ImpresoraId);
        hash.Add(NombreImpresora);
        hash.Add(ModeloImpresora);
        hash.Add(Tipo);
        hash.Add(Descripcion);
        hash.Add(PrecioKilovatioHora);
        hash.Add(PrecioReserva);
        hash.Add(TiempoReserva);
        hash.Add(PrecioSubtotal);
        return hash.ToHashCode();
    }
}
