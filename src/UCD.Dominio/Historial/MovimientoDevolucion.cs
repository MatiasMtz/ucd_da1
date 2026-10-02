using UCD.Dominio.Equipamiento;
using UCD.Dominio.Excepciones;
using UCD.Dominio.Usuarios;

namespace UCD.Dominio.Historial;

public class MovimientoDevolucion : Movimiento
{
    public UnidadFisica Unidad { get; }

    public MovimientoDevolucion(DateTime fechaHora, Usuario solicitante, UnidadFisica unidad)
        : base(fechaHora, TipoMovimiento.Devolucion, solicitante, null)
    {
        ValidarUnidad(unidad);
        Unidad = unidad;
    }

    private void ValidarUnidad(UnidadFisica unidad)
    {
        if (unidad is null)
        {
            throw new UnidadFisicaNulaExcepcion("El movimiento debe tener una unidad involucrada");
        }
    }
}
