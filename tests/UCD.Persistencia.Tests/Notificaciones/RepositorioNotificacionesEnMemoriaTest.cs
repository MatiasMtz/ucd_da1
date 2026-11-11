using UCD.Dominio.Notificaciones;
using UCD.Dominio.Prestamos;
using UCD.Persistencia.Notificaciones;
using UCD.Persistencia.Tests.Historial;

namespace UCD.Persistencia.Tests.Notificaciones;

[TestClass]
public class RepositorioNotificacionesEnMemoriaTest
{
    private readonly DateTime fechaHoraValida = new(2026, 11, 2, 9, 0, 0);

    private RepositorioNotificacionesEnMemoria repositorio = null!;
    private Prestamo prestamo = null!;

    [TestInitialize]
    public void Inicializar()
    {
        repositorio = new RepositorioNotificacionesEnMemoria();
        prestamo = new PrestamoDePrueba().Crear();
    }

    [TestMethod]
    public void ObtenerNoLeidasDe_NotificacionAgregada_LaDevuelve()
    {
        var notificacion = new NotificacionAprobacion(fechaHoraValida, prestamo);

        repositorio.Agregar(notificacion);

        CollectionAssert.AreEqual(new List<Notificacion> { notificacion },
            repositorio.ObtenerNoLeidasDe(prestamo.Solicitante).ToList());
    }

    [TestMethod]
    public void ObtenerNoLeidasDe_NotificacionDeOtroUsuario_NoLaDevuelve()
    {
        Prestamo prestamoDeOtroUsuario = new PrestamoDePrueba().Crear();
        repositorio.Agregar(new NotificacionAprobacion(fechaHoraValida, prestamoDeOtroUsuario));

        Assert.IsEmpty(repositorio.ObtenerNoLeidasDe(prestamo.Solicitante));
    }

    [TestMethod]
    public void ObtenerNoLeidasDe_NotificacionLeida_NoLaDevuelve()
    {
        var notificacion = new NotificacionAprobacion(fechaHoraValida, prestamo);
        repositorio.Agregar(notificacion);

        notificacion.MarcarComoLeida();

        Assert.IsEmpty(repositorio.ObtenerNoLeidasDe(prestamo.Solicitante));
    }

    [TestMethod]
    public void ExisteVencimientoSinLeer_VencimientoNoLeidoDelPrestamo_DevuelveTrue()
    {
        repositorio.Agregar(new NotificacionVencimiento(fechaHoraValida, prestamo));

        Assert.IsTrue(repositorio.ExisteVencimientoSinLeer(prestamo));
    }

    [TestMethod]
    public void ExisteVencimientoSinLeer_VencimientoLeido_DevuelveFalse()
    {
        var notificacion = new NotificacionVencimiento(fechaHoraValida, prestamo);
        notificacion.MarcarComoLeida();
        repositorio.Agregar(notificacion);

        Assert.IsFalse(repositorio.ExisteVencimientoSinLeer(prestamo));
    }

    [TestMethod]
    public void ExisteVencimientoSinLeer_AprobacionNoLeida_DevuelveFalse()
    {
        repositorio.Agregar(new NotificacionAprobacion(fechaHoraValida, prestamo));

        Assert.IsFalse(repositorio.ExisteVencimientoSinLeer(prestamo));
    }

    [TestMethod]
    public void ExisteVencimientoSinLeer_VencimientoDeOtroPrestamo_DevuelveFalse()
    {
        repositorio.Agregar(new NotificacionVencimiento(fechaHoraValida, new PrestamoDePrueba().Crear()));

        Assert.IsFalse(repositorio.ExisteVencimientoSinLeer(prestamo));
    }
}
