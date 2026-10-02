using UCD.Dominio.Equipamiento;
using UCD.Dominio.Excepciones;
using UCD.Dominio.Usuarios;

namespace UCD.Dominio.Historial;

public class MovimientoPrestamo : Movimiento
{
    public UnidadFisica Unidad { get; }

    public MovimientoPrestamo(DateTime fechaHora, Usuario solicitante, Usuario? resolutor, UnidadFisica unidad)
        : base(fechaHora, TipoMovimiento.Prestamo, solicitante, resolutor)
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
