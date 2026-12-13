using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Xunit.Abstractions;

namespace AppForSEII.UIT.ReservaController_test;

public sealed class ReservaUITTests : UC_UIT
{
    public ReservaUITTests(ITestOutputHelper output) : base(output)
    {
    }

    [Fact]
    public void FiltrarImpresorasPorNombreSinCoincidencias()
    {
        IniciarSesion();
        var pagina = new ReservaSeleccionPage(_driver, _output);
        pagina.Abrir(_URI);
        new WebDriverWait(_driver, TimeSpan.FromSeconds(30))
            .Until(driver => driver.FindElements(By.CssSelector("article.card")).Any());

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
        new WebDriverWait(_driver, TimeSpan.FromSeconds(30))
            .Until(driver => driver.FindElements(By.CssSelector("article.card")).Any());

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
        new WebDriverWait(_driver, TimeSpan.FromSeconds(30))
            .Until(driver => driver.FindElements(By.CssSelector("article.card")).Any());
        seleccion.AnadirPrimeraImpresora();
        new WebDriverWait(_driver, TimeSpan.FromSeconds(20))
            .Until(_ => seleccion.ImpresorasSeleccionadas == 1);
        seleccion.Continuar();

        var crear = new ReservaCrearPage(_driver, _output);
        new WebDriverWait(_driver, TimeSpan.FromSeconds(20))
            .Until(driver => driver.FindElement(By.Id("confirmar-reserva")).Displayed);
        crear.Confirmar();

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
        new WebDriverWait(_driver, TimeSpan.FromSeconds(30))
            .Until(driver => driver.FindElements(By.CssSelector("article.card")).Any());
        seleccion.AnadirPrimeraImpresora();
        new WebDriverWait(_driver, TimeSpan.FromSeconds(20))
            .Until(_ => seleccion.ImpresorasSeleccionadas == 1);
        seleccion.Continuar();

        var crear = new ReservaCrearPage(_driver, _output);
        new WebDriverWait(_driver, TimeSpan.FromSeconds(20))
            .Until(driver => driver.FindElement(By.Id("confirmar-reserva")).Displayed);
        crear.IntroducirDireccion("Calle de prueba 12");
        crear.Confirmar();

        new WebDriverWait(_driver, TimeSpan.FromSeconds(30))
            .Until(driver => driver.Url.Contains("/reservas/detalles/", StringComparison.Ordinal));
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
        var email = Environment.GetEnvironmentVariable("APPFORSEII_TEST_EMAIL");
        var password = Environment.GetEnvironmentVariable("APPFORSEII_TEST_PASSWORD");
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException(
                "Set APPFORSEII_TEST_EMAIL and APPFORSEII_TEST_PASSWORD to run functional tests.");
        }

        Perform_login(email, password);
        new WebDriverWait(_driver, TimeSpan.FromSeconds(30))
            .Until(driver => !driver.Url.Contains("/Account/Login", StringComparison.OrdinalIgnoreCase));
    }
}
