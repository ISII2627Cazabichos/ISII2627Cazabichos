using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Xunit.Abstractions;

namespace AppForSEII.UIT.ReservaController_test;

public sealed class ReservaSeleccionPage(IWebDriver driver, ITestOutputHelper output)
    : PageObject(driver, output)
{
    private WebDriverWait Wait => new(_driver, TimeSpan.FromSeconds(20));

    public IReadOnlyCollection<IWebElement> Impresoras =>
        _driver.FindElements(By.CssSelector("article.card"));

    public int ImpresorasSeleccionadas =>
        _driver.FindElements(By.CssSelector("#tabla-impresoras-seleccionadas tbody tr")).Count;

    public void Abrir(string uri) => _driver.Navigate().GoToUrl($"{uri}reservas/seleccionar");

    public void FiltrarPorNombre(string nombre)
    {
        var filtro = _driver.FindElement(By.Id("filtro-nombre"));
        filtro.Clear();
        filtro.SendKeys(nombre);
    }

    public void AnadirPrimeraImpresora() =>
        Impresoras.First().FindElement(By.CssSelector("button.btn-primary")).Click();

    public void CambiarTiempoPrimeraImpresora(string tiempo)
    {
        var selector = _driver.FindElement(
            By.CssSelector("#tabla-impresoras-seleccionadas select"));
        new SelectElement(selector).SelectByValue(tiempo);
    }

    public string TiempoPrimeraImpresora =>
        _driver.FindElement(By.CssSelector("#tabla-impresoras-seleccionadas select"))
            .GetAttribute("value")!;

    public bool PuedeContinuar =>
        _driver.FindElement(By.CssSelector("button.btn-success")).Enabled;

    public void QuitarPrimeraImpresora() =>
        _driver.FindElement(By.CssSelector("#tabla-impresoras-seleccionadas tbody button"))
            .Click();

    public void Continuar() =>
        _driver.FindElement(By.CssSelector("button.btn-success")).Click();

    public void EsperarSinResultados() =>
        Wait.Until(driver =>
            driver.FindElements(By.CssSelector("article.card")).Count == 0 &&
            driver.PageSource.Contains("No hay impresoras que coincidan", StringComparison.Ordinal));
}

public sealed class ReservaCrearPage(IWebDriver driver, ITestOutputHelper output)
    : PageObject(driver, output)
{
    public void IntroducirDireccion(string direccion) =>
        _driver.FindElement(By.Id("direccion-facturacion")).SendKeys(direccion);

    public void Confirmar() =>
        _driver.FindElement(By.Id("confirmar-reserva")).Click();

    public bool TieneErroresDeValidacion =>
        _driver.FindElements(By.CssSelector(".validation-summary-errors")).Any();

    public void VolverASeleccion() =>
        _driver.FindElement(By.Id("modificar-seleccion")).Click();
}

public sealed class ReservaDetallesPage(IWebDriver driver, ITestOutputHelper output)
    : PageObject(driver, output)
{
    private WebDriverWait Wait => new(_driver, TimeSpan.FromSeconds(30));

    public string Texto => _driver.FindElement(By.TagName("body")).Text;

    public void EsperarCargado() =>
        Wait.Until(driver =>
            driver.FindElements(By.Id("tabla-detalle-reserva")).Any() ||
            driver.PageSource.Contains("No se ha encontrado la reserva", StringComparison.Ordinal));
}
