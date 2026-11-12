using UCD.Dominio.Notificaciones;
using UCD.Dominio.Prestamos;
using UCD.Dominio.Usuarios;

namespace UCD.Servicios.Tests.Fakes;

internal class RepositorioNotificacionesFake : IRepositorioNotificaciones
{
    private readonly List<Notificacion> notificaciones = [];
    private readonly RepositorioPrestamosFake? repositorioPrestamos;

    public List<Notificacion> Actualizadas { get; } = [];

    public bool PrestamoActualizadoAntesDeCadaNotificacion { get; private set; } = true;

    public RepositorioNotificacionesFake()
    {
    }

    public RepositorioNotificacionesFake(RepositorioPrestamosFake repositorioPrestamos)
    {
        this.repositorioPrestamos = repositorioPrestamos;
    }

    public void Agregar(Notificacion notificacion)
    {
        if (repositorioPrestamos?.Actualizados.Contains(notificacion.Prestamo) == false)
        {
            PrestamoActualizadoAntesDeCadaNotificacion = false;
        }

        notificaciones.Add(notificacion);
    }

    public IReadOnlyList<Notificacion> ObtenerNoLeidasDe(Usuario destinatario)
    {
        return notificaciones
            .Where(notificacion => notificacion.Destinatario == destinatario && !notificacion.Leida)
            .ToList();
    }

    public bool ExisteVencimientoSinLeer(Prestamo prestamo)
    {
        return notificaciones
            .OfType<NotificacionVencimiento>()
            .Any(notificacion => notificacion.Prestamo == prestamo && !notificacion.Leida);
    }

    public void Actualizar(Notificacion notificacion)
    {
        Actualizadas.Add(notificacion);
    }
}
