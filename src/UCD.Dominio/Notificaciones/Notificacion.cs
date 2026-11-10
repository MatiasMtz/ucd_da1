using UCD.Dominio.Prestamos;
using UCD.Dominio.Usuarios;

namespace UCD.Dominio.Notificaciones;

public abstract class Notificacion
{
    public Prestamo Prestamo { get; }
    public Usuario Destinatario => Prestamo.Solicitante;
    public bool Leida { get; private set; }

    protected Notificacion(DateTime fechaHora, Prestamo prestamo)
    {
        Prestamo = prestamo;
    }

    public void MarcarComoLeida()
    {
        Leida = true;
    }
}
