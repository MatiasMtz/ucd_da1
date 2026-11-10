using UCD.Dominio.Prestamos;
using UCD.Dominio.Usuarios;

namespace UCD.Dominio.Notificaciones;

public abstract class Notificacion
{
    public Prestamo Prestamo { get; }
    public Usuario Destinatario => Prestamo.Solicitante;

    protected Notificacion(DateTime fechaHora, Prestamo prestamo)
    {
        Prestamo = prestamo;
    }
}
