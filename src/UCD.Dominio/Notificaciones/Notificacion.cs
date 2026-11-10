using UCD.Dominio.Prestamos;
using UCD.Dominio.Usuarios;

namespace UCD.Dominio.Notificaciones;

public abstract class Notificacion
{
    public Usuario Destinatario => null!;

    protected Notificacion(DateTime fechaHora, Prestamo prestamo)
    {
    }
}
