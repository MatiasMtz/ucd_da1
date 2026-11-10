using UCD.Dominio.Excepciones;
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

    [TestMethod]
    public void Constructor_DatosValidos_NoEstaLeida()
    {
        var notificacion = new NotificacionAprobacion(fechaHoraValida, prestamo);

        Assert.IsFalse(notificacion.Leida);
    }

    [TestMethod]
    public void MarcarComoLeida_NotificacionSinLeer_QuedaLeida()
    {
        var notificacion = new NotificacionAprobacion(fechaHoraValida, prestamo);

        notificacion.MarcarComoLeida();

        Assert.IsTrue(notificacion.Leida);
    }

    [TestMethod]
    public void Constructor_PrestamoNulo_LanzaPrestamoNuloExcepcion()
    {
        Assert.ThrowsExactly<PrestamoNuloExcepcion>(() => new NotificacionAprobacion(fechaHoraValida, null!));
    }

    [TestMethod]
    public void Constructor_FechaHoraSinValor_LanzaFechaNotificacionInvalidaExcepcion()
    {
        Assert.ThrowsExactly<FechaNotificacionInvalidaExcepcion>(() => new NotificacionAprobacion(default, prestamo));
    }

    [TestMethod]
    public void Mensaje_DatosValidos_IndicaQueLaSolicitudFueAprobada()
    {
        var notificacion = new NotificacionAprobacion(fechaHoraValida, prestamo);

        Assert.AreEqual("Tu solicitud de Notebook fue aprobada", notificacion.Mensaje);
    }
}
