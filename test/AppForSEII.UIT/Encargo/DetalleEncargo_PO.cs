
using System;
using System.Linq;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Xunit.Abstractions;
using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.Encargo
{
    public class DetalleEncargo_PO : PageObject
    {
        public DetalleEncargo_PO(
            IWebDriver driver,
            ITestOutputHelper output) : base(driver, output)
        {
        }

        public void EsperarDetalleEncargo()
        {
            new WebDriverWait(_driver, TimeSpan.FromSeconds(10))
                .Until(d =>
                    d.FindElements(By.Id("NombreApellidos")).Any());
        }

        public string ObtenerNombreApellidos()
        {
            return _driver.FindElement(
                By.Id("NombreApellidos")).Text;
        }

        public string ObtenerDireccion()
        {
            return _driver.FindElement(
                By.Id("DireccionEnvio")).Text;
        }

        public string ObtenerTelefono()
        {
            return _driver.FindElement(
                By.Id("NumeroTelefono")).Text;
        }

        public string ObtenerMetodoPago()
        {
            return _driver.FindElement(
                By.Id("MetodoPago")).Text;
        }

        public string ObtenerFechaEncargo()
        {
            return _driver.FindElement(
                By.Id("FechaEncargo")).Text;
        }

        public string ObtenerDescripcion()
        {
            return _driver.FindElement(
                By.Id("Descripcion")).Text;
        }

        public string ObtenerPrecioTotal()
        {
            return _driver.FindElement(
                By.Id("TotalPrice")).Text;
        }

        public string ObtenerTextoPiezasEncargadas()
        {
            return _driver.FindElement(
                By.Id("PiezasEncargadas")).Text;
        }

        public bool ExistePiezaEncargada(string nombrePieza)
        {
            return _driver.FindElements(
                By.Id($"EncargoItem_{nombrePieza}")).Any();
        }

        public IWebElement ObtenerFilaPieza(string nombrePieza)
        {
            return _driver.FindElement(
                By.Id($"EncargoItem_{nombrePieza}"));
        }

        public int ObtenerNumeroPiezasEncargadas()
        {
            return _driver.FindElements(
                By.CssSelector("#PiezasEncargadas tbody tr")).Count;
        }

        public bool ExisteMensajeError()
        {
            return _driver.FindElements(By.Id("MessageError"))
                .Any(e => e.Displayed && !string.IsNullOrWhiteSpace(e.Text));
        }

        public string ObtenerMensajeError()
        {
            return _driver.FindElement(By.Id("MessageError")).Text;
        }

        public bool ComprobarDatosCliente(
            string nombreApellidos,
            string direccion,
            string telefono,
            string metodoPago)
        {
            return ObtenerNombreApellidos().Contains(nombreApellidos)
                && ObtenerDireccion().Contains(direccion)
                && ObtenerTelefono().Contains(telefono)
                && ObtenerMetodoPago().Contains(metodoPago);
        }

        public bool ComprobarPiezaEncargada(
            string nombrePieza,
            string material,
            string cantidad)
        {
            if (!ExistePiezaEncargada(nombrePieza))
                return false;

            string textoFila = ObtenerFilaPieza(nombrePieza).Text;

            return textoFila.Contains(material)
                && textoFila.Contains(cantidad);
        }
    }
}
