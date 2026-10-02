using UCD.Dominio.Equipamiento;
using UCD.Dominio.Usuarios;

namespace UCD.Dominio.Historial;

public class MovimientoDevolucion : MovimientoDeUnidad
{
    public MovimientoDevolucion(DateTime fechaHora, Usuario solicitante, UnidadFisica unidad)
        : base(fechaHora, TipoMovimiento.Devolucion, solicitante, null, unidad)
    {
    }
}
