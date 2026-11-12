using UCD.Dominio.Notificaciones;
using UCD.Dominio.Prestamos;
using UCD.Dominio.Tests.Historial;

namespace UCD.Dominio.Tests.Notificaciones;

[TestClass]
public class NotificacionRechazoTest
{
    private const string Motivo = "El equipamiento está reservado para un evento";

    private readonly DateTime fechaHoraValida = new(2026, 11, 2, 9, 0, 0);
    private Prestamo prestamo = null!;

    [TestInitialize]
    public void Inicializar()
    {
        prestamo = new PrestamoDePrueba().Crear();
        prestamo.Rechazar(null, Motivo);
    }

    [TestMethod]
    public void Mensaje_PrestamoRechazado_IndicaElRechazoConSuMotivo()
    {
        var notificacion = new NotificacionRechazo(fechaHoraValida, prestamo);

        Assert.AreEqual($"Tu solicitud de Notebook fue rechazada: {Motivo}", notificacion.Mensaje);
    }
}
