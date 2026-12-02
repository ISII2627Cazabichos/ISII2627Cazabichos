namespace AppForSEII.API.DTOs.EncargoDTOs
{
    public class EncargoDetalleDTO
    {
        public EncargoDetalleDTO() { }

        public EncargoDetalleDTO(EncargoImpresion encargo)
        {
            Id = encargo.Id;
            FechaEncargo = encargo.FechaEncargo;
            NombreCliente = encargo.NombreCliente;
            ApellidosCliente = encargo.ApellidosCliente;
            DireccionEnvio = encargo.DireccionEnvio;
            NumeroTelefono = encargo.NumeroTelefono;
            Descripcion = encargo.Descripcion;
            PrecioTotal = encargo.PrecioTotal;
            MetodoPago = encargo.MetodoPago;
            LineasEncargo = encargo.LineasEncargo.Select(l => new EncargoItemDTO(
                l.Id,
                l.Pieza.Id,
                l.Pieza.Nombre,
                l.Pieza.Categoria.ToString(),
                l.Pieza.Peso,
                l.MaterialSeleccionado.Id,
                l.MaterialSeleccionado.Nombre,
                l.Cantidad,
                l.PrecioUnidad,
                l.Subtotal)).ToList();
        }
        public EncargoDetalleDTO(
            int id,
            DateTime fechaEncargo,
            string nombreCliente,
            string apellidosCliente,
            string direccionEnvio,
            string numeroTelefono,
            string? descripcion,
            decimal precioTotal,
            MetodoPago metodoPago,
            IList<EncargoItemDTO> lineasEncargo)
        {
            Id = id;
            FechaEncargo = fechaEncargo;
            NombreCliente = nombreCliente;
            ApellidosCliente = apellidosCliente;
            DireccionEnvio = direccionEnvio;
            NumeroTelefono = numeroTelefono;
            Descripcion = descripcion;
            PrecioTotal = precioTotal;
            MetodoPago = metodoPago;
            LineasEncargo = lineasEncargo;
        }

        public int Id { get; set; }
        public DateTime FechaEncargo { get; set; }
        public string NombreCliente { get; set; } 
        public string ApellidosCliente { get; set; } 
        public string DireccionEnvio { get; set; } 
        public string NumeroTelefono { get; set; } 
        public string? Descripcion { get; set; }
        public decimal PrecioTotal { get; set; }
        public MetodoPago MetodoPago { get; set; }
        public IList<EncargoItemDTO> LineasEncargo { get; set; }
            = new List<EncargoItemDTO>();

        public override bool Equals(object? obj)
        {
            return obj is EncargoDetalleDTO dto &&
                Id == dto.Id &&
                FechaEncargo.Equals(dto.FechaEncargo)  &&
                NombreCliente == dto.NombreCliente &&
                ApellidosCliente == dto.ApellidosCliente &&
                DireccionEnvio == dto.DireccionEnvio &&
                NumeroTelefono == dto.NumeroTelefono &&
                Descripcion == dto.Descripcion &&
                PrecioTotal == dto.PrecioTotal &&
                MetodoPago == dto.MetodoPago &&
                LineasEncargo.SequenceEqual(dto.LineasEncargo);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(
                Id, FechaEncargo, NombreCliente, ApellidosCliente,
                DireccionEnvio, NumeroTelefono, Descripcion, PrecioTotal);
        }
    }
}