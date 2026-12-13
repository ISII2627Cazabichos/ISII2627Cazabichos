using AppForSEII.Web.API;

namespace AppForSEII.Web;

public class ReservaStateContainer
{
    private readonly List<ImpresoraParaReservarDTO> _impresorasSeleccionadas = [];

    public ReservaCrearDTO Reserva { get; private set; } = new()
    {
        ClienteId = string.Empty,
        NombreCliente = string.Empty,
        ApellidosCliente = string.Empty,
        DireccionFacturacion = string.Empty,
        MetodoPago = MetodoPago.TarjetaCredito
    };

    public IReadOnlyList<ImpresoraParaReservarDTO> ImpresorasSeleccionadas =>
        _impresorasSeleccionadas;

    public double PrecioTotal => _impresorasSeleccionadas.Sum(impresora =>
    {
        var linea = GetLineaReserva(impresora.Id);
        return impresora.PrecioReserva * ObtenerHoras(linea.TiempoReserva);
    });

    public event Action? OnChange;

    public bool ContieneImpresora(int impresoraId) =>
        _impresorasSeleccionadas.Any(impresora => impresora.Id == impresoraId);

    public LineaReservaCrearDTO GetLineaReserva(int impresoraId) =>
        Reserva.LineasReserva.Single(linea => linea.Impresora3DId == impresoraId);

    public double GetPrecioSubtotal(int impresoraId)
    {
        var impresora = _impresorasSeleccionadas.Single(item => item.Id == impresoraId);
        var linea = GetLineaReserva(impresoraId);
        return impresora.PrecioReserva * ObtenerHoras(linea.TiempoReserva);
    }

    public void AddImpresora(ImpresoraParaReservarDTO impresora)
    {
        if (ContieneImpresora(impresora.Id))
            return;

        _impresorasSeleccionadas.Add(impresora);
        Reserva.LineasReserva.Add(new LineaReservaCrearDTO
        {
            Impresora3DId = impresora.Id,
            TiempoReserva = TiempoReserva.UnaHora
        });
        NotifyStateChanged();
    }

    public void RemoveImpresora(int impresoraId)
    {
        var impresora = _impresorasSeleccionadas.Single(item => item.Id == impresoraId);
        var linea = GetLineaReserva(impresoraId);

        _impresorasSeleccionadas.Remove(impresora);
        Reserva.LineasReserva.Remove(linea);
        NotifyStateChanged();
    }

    public void SetTiempoReserva(int impresoraId, TiempoReserva tiempoReserva)
    {
        GetLineaReserva(impresoraId).TiempoReserva = tiempoReserva;
        NotifyStateChanged();
    }

    public void ClearSelection()
    {
        _impresorasSeleccionadas.Clear();
        Reserva.LineasReserva.Clear();
        NotifyStateChanged();
    }

    public void Reset()
    {
        _impresorasSeleccionadas.Clear();
        Reserva = new ReservaCrearDTO
        {
            ClienteId = string.Empty,
            NombreCliente = string.Empty,
            ApellidosCliente = string.Empty,
            DireccionFacturacion = string.Empty,
            MetodoPago = MetodoPago.TarjetaCredito
        };
        NotifyStateChanged();
    }

    private static int ObtenerHoras(TiempoReserva tiempoReserva) =>
        tiempoReserva switch
        {
            TiempoReserva.UnaHora => 1,
            TiempoReserva.DosHoras => 2,
            TiempoReserva.TresHoras => 3,
            TiempoReserva.CuatroHoras => 4,
            TiempoReserva.CincoHoras => 5,
            TiempoReserva.UnDia => 24,
            TiempoReserva.DosDias => 48,
            _ => throw new ArgumentOutOfRangeException(nameof(tiempoReserva))
        };

    private void NotifyStateChanged() => OnChange?.Invoke();
}
