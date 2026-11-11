using UCD.Dominio.Notificaciones;
using UCD.Dominio.Prestamos;
using UCD.Dominio.Usuarios;

namespace UCD.Persistencia.Notificaciones;

public class RepositorioNotificacionesEnMemoria : IRepositorioNotificaciones
{
    private readonly List<Notificacion> notificaciones = [];

    public void Agregar(Notificacion notificacion)
    {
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
    }
}
