using UCD.Dominio.Equipamiento;
using UCD.Dominio.Prestamos;

namespace UCD.Dominio.Historial;

public class MovimientoDevolucion : MovimientoDeUnidad
{
    private MovimientoDevolucion()
    {
    }

    public MovimientoDevolucion(DateTime fechaHora, Prestamo prestamo, UnidadFisica unidad)
        : base(fechaHora, TipoMovimiento.Devolucion, prestamo, null, unidad)
    {
    }
}
