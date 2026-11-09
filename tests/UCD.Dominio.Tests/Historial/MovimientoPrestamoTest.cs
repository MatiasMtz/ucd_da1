using UCD.Dominio.Equipamiento;
using UCD.Dominio.Excepciones;
using UCD.Dominio.Historial;
using UCD.Dominio.Prestamos;
using UCD.Dominio.Usuarios;

namespace UCD.Dominio.Tests.Historial;

[TestClass]
public class MovimientoPrestamoTest
{
    private readonly DateTime fechaHoraValida = new(2026, 10, 1, 10, 30, 0);
    private Prestamo prestamo = null!;

    private Usuario resolutor = null!;
    private UnidadFisica unidad = null!;

    [TestInitialize]
    public void Inicializar()
    {
        resolutor = new Usuario("23456783", "Ana", "Gómez", "ana@ucd.edu.uy", "Clave1234");
        unidad = new UnidadFisica("EQP-0042", "Depósito Central", "SN-123456");
        prestamo = new PrestamoDePrueba().Crear();
    }

    private MovimientoPrestamo CrearMovimientoPrestamoValido()
    {
        return new MovimientoPrestamo(fechaHoraValida, prestamo, resolutor, unidad);
    }

    [TestMethod]
    public void Constructor_DatosValidos_TipoEsPrestamo()
    {
        var movimiento = CrearMovimientoPrestamoValido();

        Assert.AreEqual(TipoMovimiento.Prestamo, movimiento.Tipo);
    }

    [TestMethod]
    public void Constructor_UnidadNula_LanzaUnidadFisicaNulaExcepcion()
    {
        UnidadFisica unidadNula = null!;

        Assert.ThrowsExactly<UnidadFisicaNulaExcepcion>(() =>
            new MovimientoPrestamo(fechaHoraValida, prestamo, resolutor, unidadNula));
    }

    [TestMethod]
    public void Constructor_DatosValidos_AsignaFechaHora()
    {
        var movimiento = CrearMovimientoPrestamoValido();

        Assert.AreEqual(fechaHoraValida, movimiento.FechaHora);
    }

    [TestMethod]
    public void Constructor_DatosValidos_AsignaSolicitante()
    {
        var movimiento = CrearMovimientoPrestamoValido();

        Assert.AreSame(prestamo.Solicitante, movimiento.Solicitante);
    }

    [TestMethod]
    public void Constructor_DatosValidos_AsignaUnidad()
    {
        var movimiento = CrearMovimientoPrestamoValido();

        Assert.AreSame(unidad, movimiento.Unidad);
    }

    [TestMethod]
    public void Constructor_ConResolutor_AsignaResolutor()
    {
        var movimiento = CrearMovimientoPrestamoValido();

        Assert.AreSame(resolutor, movimiento.Resolutor);
    }

    [TestMethod]
    public void Constructor_SinResolutor_ResolutorEsNulo()
    {
        var movimiento = new MovimientoPrestamo(fechaHoraValida, prestamo, null, unidad);

        Assert.IsNull(movimiento.Resolutor);
    }

    [TestMethod]
    public void Constructor_ConPrestamo_AsignaElPrestamo()
    {
        var movimiento = new MovimientoPrestamo(fechaHoraValida, prestamo, resolutor, unidad);

        Assert.AreSame(prestamo, movimiento.Prestamo);
    }
}
