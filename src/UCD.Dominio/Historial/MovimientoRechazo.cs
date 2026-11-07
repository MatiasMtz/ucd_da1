using UCD.Dominio.Prestamos;
using UCD.Dominio.Usuarios;

namespace UCD.Dominio.Historial;

public class MovimientoRechazo : Movimiento
{
    public MovimientoRechazo(DateTime fechaHora, Usuario solicitante, Usuario? resolutor)
        : base(fechaHora, TipoMovimiento.Rechazo, solicitante, resolutor)
    {
    }

    public MovimientoRechazo(DateTime fechaHora, Prestamo prestamo, Usuario? resolutor)
        : base(fechaHora, TipoMovimiento.Rechazo, prestamo.Solicitante, resolutor)
    {
    }
}
