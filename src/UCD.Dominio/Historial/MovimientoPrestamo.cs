using UCD.Dominio.Equipamiento;
using UCD.Dominio.Prestamos;
using UCD.Dominio.Usuarios;

namespace UCD.Dominio.Historial;

public class MovimientoPrestamo : MovimientoDeUnidad
{
    private MovimientoPrestamo()
    {
    }

    public MovimientoPrestamo(DateTime fechaHora, Prestamo prestamo, Usuario? resolutor, UnidadFisica unidad)
        : base(fechaHora, TipoMovimiento.Prestamo, prestamo, resolutor, unidad)
    {
    }
}
