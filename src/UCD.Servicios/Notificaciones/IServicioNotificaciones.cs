using UCD.Dominio.Notificaciones;
using UCD.Dominio.Prestamos;
using UCD.Dominio.Usuarios;

namespace UCD.Servicios.Notificaciones;

public interface IServicioNotificaciones
{
    void GenerarVencimientos(Usuario usuario);

    void NotificarAprobacion(Prestamo prestamo);

    void NotificarRechazo(Prestamo prestamo);

    IReadOnlyList<Notificacion> ListarNoLeidas(Usuario usuario);

    void MarcarComoLeida(Usuario usuario, Notificacion notificacion);
}
