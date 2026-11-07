using UCD.Dominio.Prestamos;
using UCD.Dominio.Usuarios;

namespace UCD.Dominio.Historial;

public class MovimientoSolicitud : Movimiento
{
    public MovimientoSolicitud(DateTime fechaHora, Usuario solicitante)
        : base(fechaHora, TipoMovimiento.Solicitud, solicitante, null)
    {
    }

    public MovimientoSolicitud(DateTime fechaHora, Prestamo prestamo)
        : base(fechaHora, TipoMovimiento.Solicitud, prestamo.Solicitante, null)
    {
    }
}
