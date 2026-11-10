using UCD.Dominio.Excepciones;
using UCD.Dominio.Prestamos;
using UCD.Dominio.Usuarios;

namespace UCD.Dominio.Notificaciones;

public abstract class Notificacion
{
    public DateTime FechaHora { get; }
    public Prestamo Prestamo { get; }
    public Usuario Destinatario => Prestamo.Solicitante;
    public bool Leida { get; private set; }

    protected Notificacion(DateTime fechaHora, Prestamo prestamo)
    {
        ValidarFechaHora(fechaHora);
        ValidarPrestamo(prestamo);

        FechaHora = fechaHora;
        Prestamo = prestamo;
    }

    private void ValidarFechaHora(DateTime fechaHora)
    {
        if (fechaHora == default)
        {
            throw new FechaNotificacionInvalidaExcepcion("La notificación debe tener fecha y hora");
        }
    }

    private void ValidarPrestamo(Prestamo prestamo)
    {
        if (prestamo is null)
        {
            throw new PrestamoNuloExcepcion("La notificación debe pertenecer a un préstamo");
        }
    }

    public void MarcarComoLeida()
    {
        Leida = true;
    }
}
