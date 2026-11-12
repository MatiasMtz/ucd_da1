using UCD.Dominio.Prestamos;

namespace UCD.Dominio.Notificaciones;

public class NotificacionAprobacion : Notificacion
{
    public override string Mensaje => $"Tu solicitud de {Prestamo.TipoEquipamiento.Nombre} fue aprobada";

    private NotificacionAprobacion()
    {
    }

    public NotificacionAprobacion(DateTime fechaHora, Prestamo prestamo) : base(fechaHora, prestamo)
    {
    }
}
