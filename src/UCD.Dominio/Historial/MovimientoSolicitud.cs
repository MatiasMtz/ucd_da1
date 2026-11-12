using UCD.Dominio.Prestamos;

namespace UCD.Dominio.Historial;

public class MovimientoSolicitud : Movimiento
{
    private MovimientoSolicitud()
    {
    }

    public MovimientoSolicitud(DateTime fechaHora, Prestamo prestamo)
        : base(fechaHora, TipoMovimiento.Solicitud, prestamo, null)
    {
    }
}
