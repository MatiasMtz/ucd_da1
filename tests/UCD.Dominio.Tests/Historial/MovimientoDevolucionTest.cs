using UCD.Dominio.Equipamiento;
using UCD.Dominio.Excepciones;
using UCD.Dominio.Historial;
using UCD.Dominio.Prestamos;
using UCD.Dominio.Usuarios;

namespace UCD.Dominio.Tests.Historial;

[TestClass]
public class MovimientoDevolucionTest
{
    private readonly DateTime fechaHoraValida = new(2026, 10, 5, 16, 0, 0);

    private Usuario solicitante = null!;
    private UnidadFisica unidad = null!;
    private Prestamo prestamo = null!;

    [TestInitialize]
    public void Inicializar()
    {
        solicitante = new Usuario("12345672", "Juan", "Pérez", "juan@ucd.edu.uy", "Clave1234");
        unidad = new UnidadFisica("EQP-0042", "Depósito Central", "SN-123456");
        prestamo = PrestamoDePrueba.Crear();
    }

    private MovimientoDevolucion CrearMovimientoDevolucionValido()
    {
        return new MovimientoDevolucion(fechaHoraValida, solicitante, unidad);
    }

    [TestMethod]
    public void Constructor_DatosValidos_TipoEsDevolucion()
    {
        var movimiento = CrearMovimientoDevolucionValido();

        Assert.AreEqual(TipoMovimiento.Devolucion, movimiento.Tipo);
    }

    [TestMethod]
    public void Constructor_UnidadNula_LanzaUnidadFisicaNulaExcepcion()
    {
        UnidadFisica unidadNula = null!;

        Assert.ThrowsExactly<UnidadFisicaNulaExcepcion>(
            () => new MovimientoDevolucion(fechaHoraValida, solicitante, unidadNula));
    }

    [TestMethod]
    public void Constructor_DatosValidos_AsignaUnidad()
    {
        var movimiento = CrearMovimientoDevolucionValido();

        Assert.AreSame(unidad, movimiento.Unidad);
    }

    [TestMethod]
    public void Constructor_ConPrestamo_AsignaElPrestamo()
    {
        var movimiento = new MovimientoDevolucion(fechaHoraValida, prestamo, unidad);

        Assert.AreSame(prestamo, movimiento.Prestamo);
    }
}
