using UCD.Dominio.Notificaciones;
using UCD.Dominio.Usuarios;

namespace UCD.Servicios.Notificaciones;

public interface IServicioNotificaciones
{
    void GenerarVencimientos(Usuario usuario);

    IReadOnlyList<Notificacion> ListarNoLeidas(Usuario usuario);

    void MarcarComoLeida(Usuario usuario, Notificacion notificacion);
}
