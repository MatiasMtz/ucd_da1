using UCD.Dominio.Prestamos;

namespace UCD.Dominio.Notificaciones;

public class NotificacionAprobacion : Notificacion
{
    public NotificacionAprobacion(DateTime fechaHora, Prestamo prestamo) : base(fechaHora, prestamo)
    {
    }
}
