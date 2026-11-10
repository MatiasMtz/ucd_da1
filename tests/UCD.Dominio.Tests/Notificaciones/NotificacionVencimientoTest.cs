using UCD.Dominio.Notificaciones;
using UCD.Dominio.Prestamos;
using UCD.Dominio.Tests.Historial;

namespace UCD.Dominio.Tests.Notificaciones;

[TestClass]
public class NotificacionVencimientoTest
{
    private readonly DateTime fechaHoraValida = new(2026, 11, 2, 9, 0, 0);
    private Prestamo prestamo = null!;

    [TestInitialize]
    public void Inicializar()
    {
        prestamo = new PrestamoDePrueba().Crear();
    }

    [TestMethod]
    public void Mensaje_PrestamoVencido_IndicaLaFechaEsperadaDeDevolucion()
    {
        var notificacion = new NotificacionVencimiento(fechaHoraValida, prestamo);

        Assert.AreEqual("Tu préstamo de Notebook venció el 08/10/2026 y no fue devuelto", notificacion.Mensaje);
    }
}
