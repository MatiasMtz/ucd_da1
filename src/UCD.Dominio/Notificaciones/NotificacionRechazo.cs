using UCD.Dominio.Prestamos;

namespace UCD.Dominio.Notificaciones;

public class NotificacionRechazo : Notificacion
{
    public override string Mensaje =>
        $"Tu solicitud de {Prestamo.TipoEquipamiento.Nombre} fue rechazada: {Prestamo.MotivoRechazo}";

    public NotificacionRechazo(DateTime fechaHora, Prestamo prestamo) : base(fechaHora, prestamo)
    {
    }
}
