using UCD.Dominio.Excepciones;
using UCD.Dominio.Historial;
using UCD.Dominio.Prestamos;
using UCD.Dominio.Usuarios;

namespace UCD.Dominio.Tests.Historial;

[TestClass]
public class MovimientoAprobacionTest
{
    private readonly DateTime fechaHoraValida = new(2026, 10, 1, 10, 30, 0);

    private Usuario solicitante = null!;
    private Usuario resolutor = null!;
    private Prestamo prestamo = null!;

    [TestInitialize]
    public void Inicializar()
    {
        solicitante = new Usuario("12345672", "Juan", "Pérez", "juan@ucd.edu.uy", "Clave1234");
        resolutor = new Usuario("23456783", "Ana", "Gómez", "ana@ucd.edu.uy", "Clave1234");
        prestamo = PrestamoDePrueba.Crear();
    }

    private MovimientoAprobacion CrearMovimientoAprobacionValido()
    {
        return new MovimientoAprobacion(fechaHoraValida, solicitante, resolutor);
    }

    [TestMethod]
    public void Constructor_DatosValidos_TipoEsAprobacion()
    {
        var movimiento = CrearMovimientoAprobacionValido();

        Assert.AreEqual(TipoMovimiento.Aprobacion, movimiento.Tipo);
    }

    [TestMethod]
    public void Constructor_ResolutorNulo_LanzaResolutorNuloExcepcion()
    {
        Usuario resolutorNulo = null!;

        Assert.ThrowsExactly<ResolutorNuloExcepcion>(
            () => new MovimientoAprobacion(fechaHoraValida, solicitante, resolutorNulo));
    }

    [TestMethod]
    public void Constructor_FechaVacia_LanzaFechaMovimientoInvalidaExcepcion()
    {
        var fechaVacia = default(DateTime);

        Assert.ThrowsExactly<FechaMovimientoInvalidaExcepcion>(
            () => new MovimientoAprobacion(fechaVacia, solicitante, resolutor));
    }

    [TestMethod]
    public void Constructor_DatosValidos_AsignaResolutor()
    {
        var movimiento = CrearMovimientoAprobacionValido();

        Assert.AreSame(resolutor, movimiento.Resolutor);
    }

    [TestMethod]
    public void Constructor_ConPrestamo_AsignaElPrestamo()
    {
        var movimiento = new MovimientoAprobacion(fechaHoraValida, prestamo, resolutor);

        Assert.AreSame(prestamo, movimiento.Prestamo);
    }
}
