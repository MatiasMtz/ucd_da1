using UCD.Dominio.Usuarios;

namespace UCD.Servicios.Notificaciones;

public interface IServicioNotificaciones
{
    void GenerarVencimientos(Usuario usuario);
}
