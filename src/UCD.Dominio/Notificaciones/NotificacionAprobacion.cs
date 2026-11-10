using UCD.Dominio.Prestamos;

namespace UCD.Dominio.Notificaciones;

public class NotificacionAprobacion : Notificacion
{
    public override string Mensaje => "";

    public NotificacionAprobacion(DateTime fechaHora, Prestamo prestamo) : base(fechaHora, prestamo)
    {
    }
}
