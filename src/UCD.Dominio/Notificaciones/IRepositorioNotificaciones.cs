using UCD.Dominio.Usuarios;

namespace UCD.Dominio.Notificaciones;

public interface IRepositorioNotificaciones
{
    void Agregar(Notificacion notificacion);

    IReadOnlyList<Notificacion> ObtenerNoLeidasDe(Usuario destinatario);

    void Actualizar(Notificacion notificacion);
}
