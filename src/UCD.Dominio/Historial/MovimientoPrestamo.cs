using UCD.Dominio.Equipamiento;
using UCD.Dominio.Usuarios;

namespace UCD.Dominio.Historial;

public class MovimientoPrestamo : MovimientoDeUnidad
{
    public MovimientoPrestamo(DateTime fechaHora, Usuario solicitante, Usuario? resolutor, UnidadFisica unidad)
        : base(fechaHora, TipoMovimiento.Prestamo, solicitante, resolutor, unidad)
    {
    }
}
