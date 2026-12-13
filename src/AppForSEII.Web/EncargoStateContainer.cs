using AppForSEII.Web.API;

namespace AppForSEII.Web
{
    /// <summary>
    /// Línea del carrito (cola de impresión). Guarda los datos necesarios para
    /// mostrar la línea en pantalla; al confirmar se convierte en LineaEncargoCrearDTO.
    /// </summary>
    public class CarritoEncargoItem
    {
        public int PiezaId { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;
        public double Peso { get; set; }
        public int MaterialId { get; set; }
        public string NombreMaterial { get; set; } = string.Empty;
        public double PrecioUnidad { get; set; }
        public int Cantidad { get; set; } = 1;
        public double Subtotal => PrecioUnidad * Cantidad;
        public List<MaterialOpcionDTO> MaterialesValidos { get; set; } = new();
    }

    /// <summary>
    /// Mantiene el encargo en curso entre las páginas del caso de uso
    /// (selección de piezas -> formulario -> detalle).
    /// Se registra con AddScoped: un carrito por sesión de usuario.
    /// </summary>
    public class EncargoStateContainer
    {
        // DTO que se enviará por POST (datos del cliente + líneas)
        public EncargoCrearDTO Encargo { get; private set; } = NuevoEncargo();

        // Carrito con los datos necesarios para pintar la IU
        public List<CarritoEncargoItem> Carrito { get; private set; } = new();

        public double PrecioTotal { get; private set; }

        private static EncargoCrearDTO NuevoEncargo() => new EncargoCrearDTO()
        {
            ClienteId = string.Empty,
            NombreCliente = string.Empty,
            ApellidosCliente = string.Empty,
            DireccionEnvio = string.Empty,
            NumeroTelefono = string.Empty,
            Descripcion = string.Empty,
            MetodoPago = MetodoPago.TarjetaCredito,
            LineasEncargo = new List<LineaEncargoCrearDTO>()
        };

        // Añade una pieza; si ya estaba en el carrito, suma la cantidad
        public void AddPiezaToEncargo(Pieza3dParaEncargarDTO pieza, int cantidad = 1)
        {
            if (cantidad < 1) cantidad = 1;

            var existente = Carrito.FirstOrDefault(i => i.PiezaId == pieza.Id);
            if (existente != null)
            {
                existente.Cantidad += cantidad;
            }
            else
            {
                Carrito.Add(new CarritoEncargoItem()
                {
                    PiezaId = pieza.Id,
                    Nombre = pieza.Nombre,
                    Categoria = pieza.Categoria,
                    Peso = pieza.Peso,
                    MaterialId = pieza.MaterialPorDefectoId,
                    NombreMaterial = pieza.MaterialPorDefecto,
                    PrecioUnidad = pieza.PrecioUnitario,
                    Cantidad = cantidad,
                    MaterialesValidos = pieza.MaterialesValidos?.ToList() ?? new List<MaterialOpcionDTO>()
                });
            }
            Recalcular();
        }

        public void RemoveLinea(CarritoEncargoItem item)
        {
            Carrito.Remove(item);
            Recalcular();
        }

        public void CambiarCantidad(CarritoEncargoItem item, int cantidad)
        {
            item.Cantidad = cantidad < 1 ? 1 : cantidad;
            Recalcular();
        }

        // Flujo alternativo 7.3: cambiar el material por otro válido para la pieza
        public void CambiarMaterial(CarritoEncargoItem item, int materialId)
        {
            var material = item.MaterialesValidos.FirstOrDefault(m => m.Id == materialId);
            if (material == null) return;

            item.MaterialId = material.Id;
            item.NombreMaterial = material.Nombre;
            item.PrecioUnidad = material.PrecioUnidad;
            Recalcular();
        }

        public void ClearCart()
        {
            Carrito.Clear();
            Recalcular();
        }

        // El encargo se ha procesado: se parte de un encargo vacío
        public void EncargoProcesado()
        {
            Encargo = NuevoEncargo();
            Carrito = new List<CarritoEncargoItem>();
            PrecioTotal = 0;
        }

        private void Recalcular()
        {
            PrecioTotal = Carrito.Sum(i => i.Subtotal);
            // Se mantiene sincronizado el DTO que se enviará a la API
            Encargo.LineasEncargo = Carrito
                .Select(i => new LineaEncargoCrearDTO()
                {
                    PiezaId = i.PiezaId,
                    MaterialId = i.MaterialId,
                    Cantidad = i.Cantidad
                })
                .ToList();    
        }
    }
}