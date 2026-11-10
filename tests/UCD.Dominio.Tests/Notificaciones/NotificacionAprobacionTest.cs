using UCD.Dominio.Notificaciones;
using UCD.Dominio.Prestamos;
using UCD.Dominio.Tests.Historial;

namespace UCD.Dominio.Tests.Notificaciones;

[TestClass]
public class NotificacionAprobacionTest
{
    private readonly DateTime fechaHoraValida = new(2026, 11, 2, 9, 0, 0);
    private Prestamo prestamo = null!;

    [TestInitialize]
    public void Inicializar()
    {
        prestamo = new PrestamoDePrueba().Crear();
    }

    [TestMethod]
    public void Constructor_DatosValidos_DestinatarioEsElSolicitante()
    {
        var notificacion = new NotificacionAprobacion(fechaHoraValida, prestamo);

        Assert.AreSame(prestamo.Solicitante, notificacion.Destinatario);
    }
}
