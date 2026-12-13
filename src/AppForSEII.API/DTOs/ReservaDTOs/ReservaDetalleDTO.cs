namespace AppForSEII.API.DTOs.ReservaDTOs;

public class ReservaDetalleDTO
{
    public ReservaDetalleDTO(
        int id,
        DateTime fechaReserva,
        string nombreCliente,
        string apellidosCliente,
        string direccionFacturacion,
        decimal precioTotal,
        string metodoPago,
        IList<ReservaItemDTO> lineasReserva,
        string clienteId)
    {
        Id = id;
        FechaReserva = fechaReserva;
        NombreCliente = nombreCliente;
        ApellidosCliente = apellidosCliente;
        DireccionFacturacion = direccionFacturacion;
        PrecioTotal = precioTotal;
        MetodoPago = metodoPago;
        LineasReserva = lineasReserva;
        ClienteId = clienteId;
    }

    public int Id { get; set; }
    public DateTime FechaReserva { get; set; }
    public string NombreCliente { get; set; }
    public string ApellidosCliente { get; set; }
    public string DireccionFacturacion { get; set; }
    public decimal PrecioTotal { get; set; }
    public string MetodoPago { get; set; }
    public IList<ReservaItemDTO> LineasReserva { get; set; }
    public string ClienteId { get; set; }

    public override bool Equals(object? obj)
    {
        return obj is ReservaDetalleDTO dto &&
               Id == dto.Id &&
               FechaReserva == dto.FechaReserva &&
               NombreCliente == dto.NombreCliente &&
               ApellidosCliente == dto.ApellidosCliente &&
               DireccionFacturacion == dto.DireccionFacturacion &&
               PrecioTotal == dto.PrecioTotal &&
               MetodoPago == dto.MetodoPago &&
               ClienteId == dto.ClienteId &&
               LineasReserva.SequenceEqual(dto.LineasReserva);
    }

    public override int GetHashCode() =>
        HashCode.Combine(Id, FechaReserva, NombreCliente, ApellidosCliente, DireccionFacturacion, MetodoPago, ClienteId, LineasReserva.Count);
}
