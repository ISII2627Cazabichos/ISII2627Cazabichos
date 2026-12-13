
using System;
using AppForSEII.UIT.Shared;
using Xunit;
using Xunit.Abstractions;

namespace AppForSEII.UIT.Encargo
{
    public class CU_EncargoPieza3dUIT : UC_UIT
    {
        private const string Usuario =
            "Daniel.Balan@alu.uclm.es";

        private const string RutaListaPiezas =
            "encargos/listapiezas3dparaencargar";

        public CU_EncargoPieza3dUIT(ITestOutputHelper output)
            : base(output)
        {
        }

        // ----------------------------------------------------
        // MÉTODOS AUXILIARES
        // ----------------------------------------------------

        private void IniciarSesion()
        {
            string? password =
                Environment.GetEnvironmentVariable(
                    "APPFORSEII_TEST_PASSWORD");

            Assert.False(
                string.IsNullOrWhiteSpace(password),
                "Debes configurar la variable APPFORSEII_TEST_PASSWORD.");

            Initial_step_opening_the_web_page();

            Perform_login(Usuario, password!);
        }

        private ListaPieza3dParaEncargar_PO AbrirListaPiezas()
        {
            _driver.Navigate().GoToUrl(_URI + RutaListaPiezas);

            var pagina =
                new ListaPieza3dParaEncargar_PO(_driver, _output);

            pagina.EsperarTablaPiezas();

            return pagina;
        }

        // ----------------------------------------------------
        // CP01 - CARGAR PIEZAS DISPONIBLES
        // ----------------------------------------------------

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void Test01_LoadPiezas()
        {
            // Arrange
            IniciarSesion();

            var pagina = AbrirListaPiezas();

            // Act
            int numeroPiezas = pagina.ObtenerNumeroFilasPiezas();

            // Assert
            Assert.True(
                numeroPiezas > 0,
                "La lista debería mostrar piezas disponibles.");

            Assert.True(
                pagina.ExistePieza("Adorno"),
                "La pieza Adorno debería aparecer en el listado.");
        }

        // ----------------------------------------------------
        // CP02 - BUSCAR PIEZA POR NOMBRE
        // ----------------------------------------------------

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void Test02_SearchByName()
        {
            // Arrange
            IniciarSesion();

            var pagina = AbrirListaPiezas();

            // Act
            pagina.BuscarPorNombre("Adorno");

            // Assert
            Assert.True(
                pagina.ExistePieza("Adorno"),
                "La búsqueda debería mostrar la pieza Adorno.");

            Assert.Equal(
                1,
                pagina.ObtenerNumeroFilasPiezas());
        }

        // ----------------------------------------------------
        // CP03 - BUSCAR PIEZA POR CATEGORÍA
        // ----------------------------------------------------

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void Test03_SearchByCategory()
        {
            // Arrange
            IniciarSesion();

            var pagina = AbrirListaPiezas();

            // Act
            pagina.BuscarPorCategoria("Decoracion");

            // Assert
            Assert.True(
                pagina.ObtenerNumeroFilasPiezas() > 0,
                "Deberían aparecer piezas de la categoría Decoracion.");

            Assert.True(
                pagina.ExistePieza("Adorno"),
                "Adorno debería aparecer en la categoría Decoracion.");
        }

        // ----------------------------------------------------
        // CP04 - BUSCAR POR NOMBRE Y CATEGORÍA
        // ----------------------------------------------------

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void Test04_SearchByNameAndCategory()
        {
            // Arrange
            IniciarSesion();

            var pagina = AbrirListaPiezas();

            // Act
            pagina.BuscarPorNombreYCategoria(
                "Adorno",
                "Decoracion");

            // Assert
            Assert.True(
                pagina.ExistePieza("Adorno"),
                "La búsqueda combinada debería mostrar Adorno.");

            Assert.Equal(
                1,
                pagina.ObtenerNumeroFilasPiezas());
        }

        // ----------------------------------------------------
        // CP07 - AÑADIR PIEZAS A LA COLA
        // ----------------------------------------------------

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void Test07_AddPiecesAndUpdateTotal()
        {
            // Arrange
            IniciarSesion();

            var pagina = AbrirListaPiezas();

            // Act
            pagina.AnadirPieza("Adorno", 1);

            // Assert
            Assert.True(
                pagina.ObtenerNumeroPiezas() > 0,
                "El número de piezas del carrito debería aumentar.");

            Assert.True(
                pagina.ExistePiezaEnCola("Adorno"),
                "Adorno debería aparecer en la cola de impresión.");
        }

        // ----------------------------------------------------
        // CP08 - NO PERMITIR FINALIZAR CON EL CARRITO VACÍO
        // ----------------------------------------------------

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void Test08_EmptyCart()
        {
            // Arrange
            IniciarSesion();

            var pagina = AbrirListaPiezas();

            // Assert
            Assert.True(
                pagina.FinalizarEncargoEstaDeshabilitado(),
                "No debería permitirse finalizar un encargo con el carrito vacío.");
        }
    }
}
