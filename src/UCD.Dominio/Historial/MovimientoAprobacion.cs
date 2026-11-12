using UCD.Dominio.Prestamos;
using UCD.Dominio.Usuarios;

namespace UCD.Dominio.Historial;

public class MovimientoAprobacion : MovimientoConResolutor
{
    private MovimientoAprobacion()
    {
    }

    public MovimientoAprobacion(DateTime fechaHora, Prestamo prestamo, Usuario resolutor)
        : base(fechaHora, TipoMovimiento.Aprobacion, prestamo, resolutor)
    {
    }
}
