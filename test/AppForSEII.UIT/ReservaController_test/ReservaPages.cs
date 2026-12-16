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

    public void EsperarImpresorasCargadas()
    {
        var previousCount = 0;
        var stableSince = DateTime.UtcNow;
        Wait.Until(driver =>
        {
            try
            {
                var count = driver.FindElements(By.CssSelector("article.card")).Count;
                var isLoading = driver.FindElements(By.CssSelector("[role='status']")).Count > 0;
                if (isLoading || count == 0)
                {
                    previousCount = count;
                    stableSince = DateTime.UtcNow;
                    return false;
                }

                if (count != previousCount)
                {
                    previousCount = count;
                    stableSince = DateTime.UtcNow;
                    return false;
                }

                return DateTime.UtcNow - stableSince >= TimeSpan.FromSeconds(1);
            }
            catch (StaleElementReferenceException)
            {
                previousCount = 0;
                stableSince = DateTime.UtcNow;
                return false;
            }
        });
    }
    public void FiltrarPorTipo(string tipo) =>
    new SelectElement(_driver.FindElement(By.Id("filtro-tipo"))).SelectByValue(tipo);
    public void FiltrarPorNombre(string nombre)
    {
        var filtro = _driver.FindElement(By.Id("filtro-nombre"));
        filtro.Clear();
        filtro.SendKeys(nombre);
    }

    public void AnadirPrimeraImpresora() =>
        ClickWhenReady(By.CssSelector("article.card button.btn-primary"));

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
        ClickWhenReady(By.CssSelector("#tabla-impresoras-seleccionadas tbody button"));

    public void Continuar() =>
        ClickWhenReady(By.CssSelector("button.btn-success"));

    public void EsperarSinResultados() =>
        Wait.Until(driver =>
            driver.FindElements(By.CssSelector("article.card")).Count == 0 &&
            driver.PageSource.Contains("No hay impresoras que coincidan", StringComparison.Ordinal));

    private void ClickWhenReady(By locator)
    {
        Wait.Until(driver =>
        {
            try
            {
                var element = driver.FindElement(locator);
                if (!element.Displayed || !element.Enabled)
                    return false;

                ((IJavaScriptExecutor)driver).ExecuteScript(
                    "arguments[0].scrollIntoView({ block: 'center' }); arguments[0].click();",
                    element);
                return true;
            }
            catch (NoSuchElementException)
            {
                return false;
            }
            catch (StaleElementReferenceException)
            {
                return false;
            }
        });
    }
}

public sealed class ReservaCrearPage(IWebDriver driver, ITestOutputHelper output)
    : PageObject(driver, output)
{
    public void EsperarFormularioCargado()
    {
        var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
        var readySince = DateTime.UtcNow;
        var wasReady = false;
        wait.Until(driver =>
        {
            try
            {
                var button = driver.FindElements(By.Id("confirmar-reserva"))
                    .FirstOrDefault(element => element.Displayed);
                var isLoading = driver.FindElements(By.CssSelector("[role='status']")).Count > 0;
                if (button is null || isLoading)
                {
                    wasReady = false;
                    return false;
                }

                if (!wasReady)
                {
                    wasReady = true;
                    readySince = DateTime.UtcNow;
                    return false;
                }

                return DateTime.UtcNow - readySince >= TimeSpan.FromSeconds(1);
            }
            catch (StaleElementReferenceException)
            {
                wasReady = false;
                return false;
            }
        });
    }

    public void IntroducirNombre(string nombre) => IntroducirTexto("nombre-cliente", nombre);

    public void IntroducirApellidos(string apellidos) =>
        IntroducirTexto("apellidos-cliente", apellidos);

    public void IntroducirDireccion(string direccion) =>
        IntroducirTexto("direccion-facturacion", direccion);

    public void Confirmar()
    {
        var button = _driver.FindElement(By.Id("confirmar-reserva"));
        ((IJavaScriptExecutor)_driver).ExecuteScript(
            "arguments[0].scrollIntoView({ block: 'center' }); arguments[0].click();",
            button);
    }

    public bool TieneErroresDeValidacion =>
        _driver.FindElements(By.CssSelector(".validation-message"))
            .Any(message => !string.IsNullOrWhiteSpace(message.Text));

    public void VolverASeleccion() =>
        _driver.FindElement(By.Id("modificar-seleccion")).Click();

    private void IntroducirTexto(string id, string texto)
    {
        var campo = _driver.FindElement(By.Id(id));
        campo.Clear();
        campo.SendKeys(texto);
        campo.SendKeys(Keys.Tab);
    }
}

public sealed class ReservaDetallesPage(IWebDriver driver, ITestOutputHelper output)
    : PageObject(driver, output)
{
    private WebDriverWait Wait => new(_driver, TimeSpan.FromSeconds(30));

    public string Texto => _driver.FindElement(By.TagName("body")).Text;

    public void EsperarCargado() =>
        Wait.Until(driver =>
        {
            try
            {
                var tieneTitulo = driver.FindElements(By.TagName("h1"))
                    .Any(element => element.Text == "Detalles de reserva");
                var tieneEstadoFinal =
                    driver.FindElements(By.Id("tabla-detalle-reserva")).Any() ||
                    driver.FindElements(By.CssSelector(".alert-danger")).Any();
                return tieneTitulo && tieneEstadoFinal;
            }
            catch (StaleElementReferenceException)
            {
                return false;
            }
        });
}
