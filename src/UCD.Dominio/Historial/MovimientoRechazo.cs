using UCD.Dominio.Prestamos;
using UCD.Dominio.Usuarios;

namespace UCD.Dominio.Historial;

public class MovimientoRechazo : Movimiento
{
    private MovimientoRechazo()
    {
    }

    public MovimientoRechazo(DateTime fechaHora, Prestamo prestamo, Usuario? resolutor)
        : base(fechaHora, TipoMovimiento.Rechazo, prestamo, resolutor)
    {
    }
}
