using UCD.Dominio.Excepciones;
using UCD.Dominio.Historial;
using UCD.Dominio.Usuarios;
using UCD.Dominio.Prestamos;

namespace UCD.Dominio.Tests.Historial;

[TestClass]
public class MovimientoSolicitudTest
{
    private readonly DateTime fechaHoraValida = new(2026, 10, 1, 10, 30, 0);

    private Usuario solicitante = null!;

    private Prestamo prestamo = null!;

    [TestInitialize]
    public void Inicializar()
    {
        solicitante = new Usuario("12345672", "Juan", "Pérez", "juan@ucd.edu.uy", "Clave1234");
        prestamo = PrestamoDePrueba.Crear();
    }

    private MovimientoSolicitud CrearMovimientoSolicitudValido()
    {
        return new MovimientoSolicitud(fechaHoraValida, solicitante);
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

        Assert.AreSame(solicitante, movimiento.Solicitante);
    }

    [TestMethod]
    public void Constructor_FechaVacia_LanzaFechaMovimientoInvalidaExcepcion()
    {
        var fechaVacia = default(DateTime);

        Assert.ThrowsExactly<FechaMovimientoInvalidaExcepcion>(() => new MovimientoSolicitud(fechaVacia, solicitante));
    }

    [TestMethod]
    public void Constructor_SolicitanteNulo_LanzaSolicitanteNuloExcepcion()
    {
        Usuario solicitanteNulo = null!;

        Assert.ThrowsExactly<SolicitanteNuloExcepcion>(() => new MovimientoSolicitud(fechaHoraValida, solicitanteNulo));
    }

    [TestMethod]
    public void Constructor_ConPrestamo_AsignaElPrestamo()
    {
        var movimiento = new MovimientoSolicitud(fechaHoraValida, prestamo);

        Assert.AreSame(prestamo, movimiento.Prestamo);
    }
}
