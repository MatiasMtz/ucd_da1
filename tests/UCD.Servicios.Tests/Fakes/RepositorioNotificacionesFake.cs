using UCD.Dominio.Notificaciones;
using UCD.Dominio.Usuarios;

namespace UCD.Servicios.Tests.Fakes;

internal class RepositorioNotificacionesFake : IRepositorioNotificaciones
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
}
