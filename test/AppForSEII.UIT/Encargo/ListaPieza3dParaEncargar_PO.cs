
using System;
using System.Linq;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Xunit.Abstractions;
using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.Encargo
{
    public class ListaPieza3dParaEncargar_PO : PageObject
    {
        public ListaPieza3dParaEncargar_PO(
            IWebDriver driver,
            ITestOutputHelper output) : base(driver, output)
        {
        }

        private IWebElement TablaPiezas =>
            _driver.FindElement(By.Id("TablePiezas"));

        private IWebElement InputNombre =>
            _driver.FindElement(By.Id("inputNombre"));

        private IWebElement SelectCategoria =>
            _driver.FindElement(By.Id("selectCategoria"));

        private IWebElement BotonBuscar =>
            _driver.FindElement(By.Id("searchPiezas"));

        private IWebElement BotonFinalizar =>
            _driver.FindElement(By.Id("FinalizarEncargo"));

        private IWebElement NumeroPiezas =>
            _driver.FindElement(By.Id("NumeroPiezas"));

        public void EsperarTablaPiezas()
        {
            new WebDriverWait(_driver, TimeSpan.FromSeconds(10))
                .Until(d => d.FindElement(By.Id("TablePiezas")).Displayed);
        }

        public void IntroducirNombrePieza(string nombre)
        {
            InputNombre.Clear();
            InputNombre.SendKeys(nombre);
        }

        public void SeleccionarCategoria(string categoria)
        {
            new SelectElement(SelectCategoria).SelectByText(categoria);
        }

        public void BuscarPiezas()
        {
            BotonBuscar.Click();
            EsperarTablaPiezas();
        }

        public void BuscarPorNombre(string nombre)
        {
            IntroducirNombrePieza(nombre);
            BuscarPiezas();
        }

        public void BuscarPorCategoria(string categoria)
        {
            SeleccionarCategoria(categoria);
            BuscarPiezas();
        }

        public void BuscarPorNombreYCategoria(
            string nombre,
            string categoria)
        {
            IntroducirNombrePieza(nombre);
            SeleccionarCategoria(categoria);
            BuscarPiezas();
        }

        public int ObtenerNumeroFilasPiezas()
        {
            return TablaPiezas.FindElements(By.CssSelector("tbody tr")).Count;
        }

        public bool ExistePieza(string nombre)
        {
            return _driver.FindElements(By.Id($"Pieza_{nombre}")).Any();
        }

        public void AnadirPieza(string nombre)
        {
            var boton = _driver.FindElement(
                By.Id($"addPieza_{nombre}"));

            boton.Click();
        }

        public void IntroducirCantidad(string nombre, int cantidad)
        {
            var input = _driver.FindElement(
                By.Id($"cantidad_{nombre}"));

            input.Clear();
            input.SendKeys(cantidad.ToString());
        }

        public void AnadirPieza(string nombre, int cantidad)
        {
            IntroducirCantidad(nombre, cantidad);
            AnadirPieza(nombre);
        }

        public int ObtenerNumeroPiezas()
        {
            string texto = NumeroPiezas.Text;

            var numero = new string(texto.Where(char.IsDigit).ToArray());

            return string.IsNullOrEmpty(numero)
                ? 0
                : int.Parse(numero);
        }

        public void MostrarColaImpresion()
        {
            _driver.FindElement(By.Id("showEncargoCart")).Click();
        }

        public bool ExistePiezaEnCola(string nombre)
        {
            return _driver.FindElements(
                By.Id($"PiezaSelected_{nombre}")).Any();
        }

        public void EliminarPiezaDeCola(string nombre)
        {
            var elemento = _driver.FindElement(
                By.Id($"PiezaSelected_{nombre}"));

            elemento.Click();
        }

        public bool FinalizarEncargoEstaDeshabilitado()
        {
            return !BotonFinalizar.Enabled;
        }

        public void FinalizarEncargo()
        {
            BotonFinalizar.Click();
        }

        public string ObtenerMensajeError()
        {
            return _driver.FindElement(By.Id("MessageError")).Text;
        }

        public bool ExisteMensajeError()
        {
            return _driver.FindElements(By.Id("MessageError"))
                .Any(e => e.Displayed && !string.IsNullOrWhiteSpace(e.Text));
        }

        public bool TablaContienePieza(string nombre)
        {
            return TablaPiezas.Text.Contains(nombre);
        }
    }
}
