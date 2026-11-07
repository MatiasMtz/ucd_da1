using UCD.Dominio.Historial;
using UCD.Dominio.Prestamos;
using UCD.Dominio.Usuarios;

namespace UCD.Dominio.Tests.Historial;

[TestClass]
public class MovimientoRechazoTest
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

    private MovimientoRechazo CrearMovimientoRechazoValido()
    {
        return new MovimientoRechazo(fechaHoraValida, solicitante, resolutor);
    }

    [TestMethod]
    public void Constructor_DatosValidos_TipoEsRechazo()
    {
        var movimiento = CrearMovimientoRechazoValido();

        Assert.AreEqual(TipoMovimiento.Rechazo, movimiento.Tipo);
    }

    [TestMethod]
    public void Constructor_RechazoDelSistema_ResolutorEsNulo()
    {
        var movimiento = new MovimientoRechazo(fechaHoraValida, solicitante, null);

        Assert.IsNull(movimiento.Resolutor);
    }

    [TestMethod]
    public void Constructor_DatosValidos_AsignaResolutor()
    {
        var movimiento = CrearMovimientoRechazoValido();

        Assert.AreSame(resolutor, movimiento.Resolutor);
    }

    [TestMethod]
    public void Constructor_ConPrestamo_AsignaElPrestamo()
    {
        var movimiento = new MovimientoRechazo(fechaHoraValida, prestamo, resolutor);

        Assert.AreSame(prestamo, movimiento.Prestamo);
    }
}
