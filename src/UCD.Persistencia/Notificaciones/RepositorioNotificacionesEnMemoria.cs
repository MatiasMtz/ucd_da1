using UCD.Dominio.Notificaciones;
using UCD.Dominio.Usuarios;

namespace UCD.Persistencia.Notificaciones;

public class RepositorioNotificacionesEnMemoria : IRepositorioNotificaciones
{
    public void Agregar(Notificacion notificacion)
    {
    }

    public IReadOnlyList<Notificacion> ObtenerNoLeidasDe(Usuario destinatario)
    {
        return [];
    }
}
