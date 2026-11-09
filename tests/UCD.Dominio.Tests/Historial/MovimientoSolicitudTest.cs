using UCD.Dominio.Equipamiento;
using UCD.Dominio.Excepciones;
using UCD.Dominio.Historial;
using UCD.Dominio.Prestamos;

namespace UCD.Dominio.Tests.Historial;

[TestClass]
public class MovimientoSolicitudTest
{
    private readonly DateTime fechaHoraValida = new(2026, 10, 1, 10, 30, 0);

    private Prestamo prestamo = null!;

    [TestInitialize]
    public void Inicializar()
    {
        prestamo = new PrestamoDePrueba().Crear();
    }

    private MovimientoSolicitud CrearMovimientoSolicitudValido()
    {
        return new MovimientoSolicitud(fechaHoraValida, prestamo);
    }

    [TestMethod]
    public void Constructor_DatosValidos_TipoEsSolicitud()
    {
        var movimiento = CrearMovimientoSolicitudValido();

        Assert.AreEqual(TipoMovimiento.Solicitud, movimiento.Tipo);
    }

    [TestMethod]
    public void Constructor_DatosValidos_AsignaSolicitante()
    {
        var movimiento = CrearMovimientoSolicitudValido();

        Assert.AreSame(prestamo.Solicitante, movimiento.Solicitante);
    }

    [TestMethod]
    public void Constructor_FechaVacia_LanzaFechaMovimientoInvalidaExcepcion()
    {
        var fechaVacia = default(DateTime);

        Assert.ThrowsExactly<FechaMovimientoInvalidaExcepcion>(() => new MovimientoSolicitud(fechaVacia, prestamo));
    }

    [TestMethod]
    public void Constructor_ConPrestamo_AsignaElPrestamo()
    {
        var movimiento = new MovimientoSolicitud(fechaHoraValida, prestamo);

        Assert.AreSame(prestamo, movimiento.Prestamo);
    }

    [TestMethod]
    public void Constructor_PrestamoNulo_LanzaPrestamoNuloExcepcion()
    {
        Prestamo prestamoNulo = null!;

        Assert.ThrowsExactly<PrestamoNuloExcepcion>(() => new MovimientoSolicitud(fechaHoraValida, prestamoNulo));
    }

    [TestMethod]
    public void Catalogo_TipoDelPrestamoEnUnCatalogo_EsEseCatalogo()
    {
        var catalogo = new Catalogo { Nombre = "Informática" };
        catalogo.AgregarTipoEquipamiento(prestamo.TipoEquipamiento);
        var movimiento = new MovimientoSolicitud(fechaHoraValida, prestamo);

        Assert.AreSame(catalogo, movimiento.Catalogo);
    }
}
