
using System;
using System.Linq;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Xunit.Abstractions;
using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.Encargo
{
    public class CrearEncargo_PO : PageObject
    {
        public CrearEncargo_PO(
            IWebDriver driver,
            ITestOutputHelper output) : base(driver, output)
        {
        }

        private IWebElement Nombre =>
            _driver.FindElement(By.Id("Nombre"));

        private IWebElement Apellidos =>
            _driver.FindElement(By.Id("Apellidos"));

        private IWebElement Direccion =>
            _driver.FindElement(By.Id("DireccionEnvio"));

        private IWebElement Telefono =>
            _driver.FindElement(By.Id("NumeroTelefono"));

        private IWebElement Descripcion =>
            _driver.FindElement(By.Id("Descripcion"));

        private IWebElement MetodoPago =>
            _driver.FindElement(By.Id("MetodoPago"));

        private IWebElement BotonSubmit =>
            _driver.FindElement(By.Id("Submit"));

        private IWebElement TablaLineas =>
            _driver.FindElement(By.Id("TableOfLineasEncargo"));

        public void EsperarFormulario()
        {
            new WebDriverWait(_driver, TimeSpan.FromSeconds(60))
                .Until(d => d.FindElement(By.Id("Nombre")).Displayed);
        }

        public void IntroducirNombre(string nombre)
        {
            Nombre.Clear();
            Nombre.SendKeys(nombre);
        }

        public void IntroducirApellidos(string apellidos)
        {
            Apellidos.Clear();
            Apellidos.SendKeys(apellidos);
        }

        public void IntroducirDireccion(string direccion)
        {
            Direccion.Clear();
            Direccion.SendKeys(direccion);
        }

        public void IntroducirTelefono(string telefono)
        {
            Telefono.Clear();
            Telefono.SendKeys(telefono);
        }

        public void IntroducirDescripcion(string descripcion)
        {
            Descripcion.Clear();
            Descripcion.SendKeys(descripcion);
        }

        public void SeleccionarMetodoPago(string metodo)
        {
            new SelectElement(MetodoPago).SelectByText(metodo);
        }

        public void RellenarFormulario(
            string nombre,
            string apellidos,
            string direccion,
            string telefono,
            string metodoPago,
            string descripcion = "")
        {
            IntroducirNombre(nombre);
            IntroducirApellidos(apellidos);
            IntroducirDireccion(direccion);
            IntroducirTelefono(telefono);
            SeleccionarMetodoPago(metodoPago);
            IntroducirDescripcion(descripcion);
        }

        public void ConfirmarEncargo()
        {
            BotonSubmit.Click();
        }

        public bool BotonConfirmarDeshabilitado()
        {
            return !BotonSubmit.Enabled;
        }

        public void ModificarPiezas()
        {
            _driver.FindElement(By.Id("ModifyPiezas")).Click();
        }

        public void CambiarCantidad(string nombrePieza, int cantidad)
        {
            var fila = ObtenerFilaPieza(nombrePieza);

            var input = fila.FindElement(By.CssSelector("input"));

            input.Clear();
            input.SendKeys(cantidad.ToString());
        }

        public void CambiarMaterial(string nombrePieza, string materialId)
        {
            var fila = ObtenerFilaPieza(nombrePieza);

            var select = fila.FindElement(By.CssSelector("select"));

            new SelectElement(select).SelectByValue(materialId);
        }

        public IWebElement ObtenerFilaPieza(string nombrePieza)
        {
            return TablaLineas.FindElements(By.CssSelector("tbody tr"))
                .First(f => f.Text.Contains(nombrePieza));
        }

        public bool ExisteLineaEncargo(string nombrePieza)
        {
            return TablaLineas.FindElements(By.CssSelector("tbody tr"))
                .Any(f => f.Text.Contains(nombrePieza));
        }

        public int ObtenerNumeroLineasEncargo()
        {
            return TablaLineas.FindElements(By.CssSelector("tbody tr")).Count;
        }

        public string ObtenerPrecioTotal()
        {
            return _driver.FindElement(By.Id("TotalPrice")).Text;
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

        public bool ExisteErrorValidacion()
        {
            return _driver.FindElements(By.Id("ValidationError"))
                .Any(e => e.Displayed && !string.IsNullOrWhiteSpace(e.Text));
        }

        public bool ExisteDialogoConfirmacion()
        {
            return _driver.FindElements(By.Id("Button_DialogOK"))
                .Any(e => e.Displayed);
        }

        public void AceptarDialogo()
        {
            new WebDriverWait(_driver, TimeSpan.FromSeconds(10))
                .Until(d =>
                {
                    var botones = d.FindElements(
                        By.Id("Button_DialogOK"));

                    return botones.Any(b => b.Displayed && b.Enabled);
                });

            _driver.FindElement(By.Id("Button_DialogOK")).Click();
        }

        public string ObtenerTextoTabla()
        {
            return TablaLineas.Text;
        }

        public bool TablaContienePieza(string nombrePieza)
        {
            return ObtenerTextoTabla().Contains(nombrePieza);
        }
    }
}
