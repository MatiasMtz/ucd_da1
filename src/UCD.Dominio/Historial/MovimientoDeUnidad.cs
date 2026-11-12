using UCD.Dominio.Equipamiento;
using UCD.Dominio.Excepciones;
using UCD.Dominio.Prestamos;
using UCD.Dominio.Usuarios;

namespace UCD.Dominio.Historial;

public abstract class MovimientoDeUnidad : Movimiento
{
    public UnidadFisica Unidad { get; }

    protected MovimientoDeUnidad()
    {
        Unidad = null!;
    }

    protected MovimientoDeUnidad(DateTime fechaHora, TipoMovimiento tipo, Prestamo prestamo, Usuario? resolutor, UnidadFisica unidad)
        : base(fechaHora, tipo, prestamo, resolutor)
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
