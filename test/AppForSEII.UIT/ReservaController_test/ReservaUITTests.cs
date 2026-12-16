using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Xunit.Abstractions;

namespace AppForSEII.UIT.ReservaController_test;
//dotnet run --project src\AppForSEII.API\AppForSEII.API.csproj --launch-profile https
//dotnet run --project src\AppForSEII.Web\AppForSEII.Web.csproj --launch-profile https
//dotnet dev-certs https --trust
public sealed class ReservaUITTests : UC_UIT
{
    private const string DefaultTestEmail = "reserva.uit@example.com";
    private const string DefaultTestPassword = "ReservaUIT123!";

    public ReservaUITTests(ITestOutputHelper output) : base(output)
    {
    }
    //Exámen sprint 3
    [Fact]
    public void ExamenFiltroYBorrado()
    {
        IniciarSesion();
    var seleccion = new ReservaSeleccionPage(_driver, _output);
        seleccion.Abrir(_URI);
        seleccion.EsperarImpresorasCargadas();
        //1)Filtra por categoría
        seleccion.FiltrarPorTipo("Resina");
        //2)Añade la impresora por categoría
        seleccion.AnadirPrimeraImpresora();
        //limpiar filtro
        seleccion.FiltrarPorTipo("");
        seleccion.FiltrarPorNombre("");
        //3)Filtrar por nombre
        seleccion.FiltrarPorNombre("Prusa");
        //4)Añade la impresora por nombre
        seleccion.AnadirPrimeraImpresora();
        //5)Borra la primera impresora
        seleccion.QuitarPrimeraImpresora();
        //verificar que queda 1
        Assert.Equal(1, seleccion.ImpresorasSeleccionadas);
        seleccion.Continuar();

        var crear = new ReservaCrearPage(_driver, _output);
    crear.EsperarFormularioCargado();
    crear.IntroducirNombre("Cliente UIT");
    crear.IntroducirApellidos("Pruebas");
    crear.IntroducirDireccion("Calle de prueba 12");
    crear.Confirmar();
        //espera a la nueva página
    new WebDriverWait(_driver, TimeSpan.FromSeconds(30)).Until(d => d.Url.Contains("/reservas/detalles/", StringComparison.Ordinal));
    var detalles = new ReservaDetallesPage(_driver, _output);
    detalles.EsperarCargado();
    //verificaciones
    Assert.Contains("Cliente UIT", detalles.Texto);
    Assert.Contains("Pruebas", detalles.Texto);
    Assert.Contains("Calle de prueba 12", detalles.Texto);
    Assert.Contains("Precio total", detalles.Texto);
    }
    //fin exámen sprint 3


    [Fact]
    public void FiltrarImpresorasPorNombreSinCoincidencias()
    {
        IniciarSesion();
        var pagina = new ReservaSeleccionPage(_driver, _output);
        pagina.Abrir(_URI);
        pagina.EsperarImpresorasCargadas();

        Assert.NotEmpty(pagina.Impresoras);
        pagina.FiltrarPorNombre("sin-resultados-para-reserva");
        pagina.EsperarSinResultados();

        Assert.Empty(pagina.Impresoras);
        Assert.Contains("No hay impresoras que coincidan", _driver.PageSource);
    }

    [Fact]
    public void AnadirCambiarDuracionYQuitarImpresora()
    {
        IniciarSesion();
        var pagina = new ReservaSeleccionPage(_driver, _output);
        pagina.Abrir(_URI);
        pagina.EsperarImpresorasCargadas();

        Assert.False(pagina.PuedeContinuar);
        pagina.AnadirPrimeraImpresora();
        new WebDriverWait(_driver, TimeSpan.FromSeconds(20))
            .Until(_ => pagina.ImpresorasSeleccionadas == 1);
        pagina.CambiarTiempoPrimeraImpresora("DosHoras");

        Assert.Equal("DosHoras", pagina.TiempoPrimeraImpresora);
        Assert.True(pagina.PuedeContinuar);
        pagina.QuitarPrimeraImpresora();

        Assert.Equal(0, pagina.ImpresorasSeleccionadas);
        Assert.False(pagina.PuedeContinuar);
    }

    [Fact]
    public void DatosObligatoriosYModificacionConservanLaSeleccion()
    {
        IniciarSesion();
        var seleccion = new ReservaSeleccionPage(_driver, _output);
        seleccion.Abrir(_URI);
        seleccion.EsperarImpresorasCargadas();
        seleccion.AnadirPrimeraImpresora();
        new WebDriverWait(_driver, TimeSpan.FromSeconds(20))
            .Until(_ => seleccion.ImpresorasSeleccionadas == 1);
        seleccion.Continuar();

        var crear = new ReservaCrearPage(_driver, _output);
        crear.EsperarFormularioCargado();
        crear.Confirmar();
        new WebDriverWait(_driver, TimeSpan.FromSeconds(20))
            .Until(_ => crear.TieneErroresDeValidacion);

        Assert.True(crear.TieneErroresDeValidacion);
        crear.VolverASeleccion();
        new WebDriverWait(_driver, TimeSpan.FromSeconds(20))
            .Until(driver => driver.Url.Contains("/reservas/seleccionar", StringComparison.Ordinal));

        Assert.Equal(1, seleccion.ImpresorasSeleccionadas);
    }

    [Fact]
    public void CrearReservaMuestraSusDetalles()
    {
        IniciarSesion();
        var seleccion = new ReservaSeleccionPage(_driver, _output);
        seleccion.Abrir(_URI);
        seleccion.EsperarImpresorasCargadas();
        seleccion.AnadirPrimeraImpresora();
        new WebDriverWait(_driver, TimeSpan.FromSeconds(20))
            .Until(_ => seleccion.ImpresorasSeleccionadas == 1);
        seleccion.Continuar();

        var crear = new ReservaCrearPage(_driver, _output);
        crear.EsperarFormularioCargado();
        crear.IntroducirNombre("Cliente UIT");
        crear.IntroducirApellidos("Pruebas");
        crear.IntroducirDireccion("Calle de prueba 12");
        crear.Confirmar();

        new WebDriverWait(_driver, TimeSpan.FromSeconds(30))
            .Until(driver =>
                driver.Url.Contains("/reservas/detalles/", StringComparison.Ordinal) ||
                driver.FindElements(By.CssSelector(".alert-danger, .validation-message"))
                    .Any(element => !string.IsNullOrWhiteSpace(element.Text)));
        Assert.True(
            _driver.Url.Contains("/reservas/detalles/", StringComparison.Ordinal),
            _driver.FindElement(By.TagName("body")).Text);
        var detalles = new ReservaDetallesPage(_driver, _output);
        detalles.EsperarCargado();

        Assert.Contains("Detalles de reserva", detalles.Texto);
        Assert.Contains("Calle de prueba 12", detalles.Texto);
        Assert.Contains("Precio total", detalles.Texto);
    }

    [Fact]
    public void ReservaInexistenteMuestraAviso()
    {
        IniciarSesion();
        _driver.Navigate().GoToUrl($"{_URI}reservas/detalles/2147483647");
        var detalles = new ReservaDetallesPage(_driver, _output);
        detalles.EsperarCargado();

        Assert.Contains("No se ha encontrado la reserva", detalles.Texto);
    }
    
    private void IniciarSesion()
    {
        var configuredEmail = Environment.GetEnvironmentVariable("APPFORSEII_TEST_EMAIL");
        var configuredPassword = Environment.GetEnvironmentVariable("APPFORSEII_TEST_PASSWORD");
        var email = string.IsNullOrWhiteSpace(configuredEmail) ? DefaultTestEmail : configuredEmail;
        var password = string.IsNullOrWhiteSpace(configuredPassword) ? DefaultTestPassword : configuredPassword;

        Perform_login(email, password);
        var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(15));
        wait.Until(driver =>
            !driver.Url.Contains("/Account/Login", StringComparison.OrdinalIgnoreCase) ||
            driver.PageSource.Contains("Invalid login attempt", StringComparison.OrdinalIgnoreCase));

        if (_driver.Url.Contains("/Account/Login", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                $"Test account login failed: {_driver.FindElement(By.TagName("body")).Text}");
        }
    }
}
