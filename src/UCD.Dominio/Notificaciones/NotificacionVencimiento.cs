using UCD.Dominio.Prestamos;

namespace UCD.Dominio.Notificaciones;

public class NotificacionVencimiento : Notificacion
{
    public override string Mensaje => "";

    public NotificacionVencimiento(DateTime fechaHora, Prestamo prestamo) : base(fechaHora, prestamo)
    {
    }
}
