using UCD.Dominio.Prestamos;

namespace UCD.Dominio.Notificaciones;

public class NotificacionRechazo : Notificacion
{
    public override string Mensaje => "";

    public NotificacionRechazo(DateTime fechaHora, Prestamo prestamo) : base(fechaHora, prestamo)
    {
    }
}
