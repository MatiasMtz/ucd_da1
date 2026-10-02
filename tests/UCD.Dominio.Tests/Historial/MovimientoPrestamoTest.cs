using UCD.Dominio.Equipamiento;
using UCD.Dominio.Excepciones;
using UCD.Dominio.Historial;
using UCD.Dominio.Usuarios;

namespace UCD.Dominio.Tests.Historial;

[TestClass]
public class MovimientoPrestamoTest
{
    private readonly DateTime fechaHoraValida = new(2026, 10, 1, 10, 30, 0);

    private Usuario solicitante = null!;
    private Usuario resolutor = null!;
    private UnidadFisica unidad = null!;

    [TestInitialize]
    public void Inicializar()
    {
        solicitante = new Usuario("12345672", "Juan", "Pérez", "juan@ucd.edu.uy", "Clave1234");
        resolutor = new Usuario("23456783", "Ana", "Gómez", "ana@ucd.edu.uy", "Clave1234");
        unidad = new UnidadFisica("EQP-0042", "Depósito Central", "SN-123456");
    }

    private MovimientoPrestamo CrearMovimientoPrestamoValido()
    {
        return new MovimientoPrestamo(fechaHoraValida, solicitante, resolutor, unidad);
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

        Assert.ThrowsExactly<UnidadFisicaNulaExcepcion>(
            () => new MovimientoPrestamo(fechaHoraValida, solicitante, resolutor, unidadNula));
    }
}
