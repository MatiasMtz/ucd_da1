using UCD.Dominio.Excepciones;
using UCD.Dominio.Prestamos;
using UCD.Dominio.Usuarios;

namespace UCD.Dominio.Notificaciones;

public abstract class Notificacion
{
    public int Id { get; private set; }
    public DateTime FechaHora { get; private set; }
    public Prestamo Prestamo { get; private set; }
    public Usuario Destinatario => Prestamo.Solicitante;
    public bool Leida { get; private set; }
    public abstract string Mensaje { get; }

    protected Notificacion()
    {
        Prestamo = null!;
    }

    protected Notificacion(DateTime fechaHora, Prestamo prestamo)
    {
        ValidarFechaHora(fechaHora);
        ValidarPrestamo(prestamo);

        FechaHora = fechaHora;
        Prestamo = prestamo;
    }

    public void MarcarComoLeida()
    {
        Leida = true;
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
}
