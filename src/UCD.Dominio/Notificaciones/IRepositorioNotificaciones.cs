using UCD.Dominio.Prestamos;
using UCD.Dominio.Usuarios;

namespace UCD.Dominio.Notificaciones;

public interface IRepositorioNotificaciones
{
    void Agregar(Notificacion notificacion);

    IReadOnlyList<Notificacion> ObtenerNoLeidasDe(Usuario destinatario);

    bool ExisteVencimientoSinLeer(Prestamo prestamo);

    void Actualizar(Notificacion notificacion);
}
