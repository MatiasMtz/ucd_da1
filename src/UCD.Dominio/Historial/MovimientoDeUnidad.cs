using UCD.Dominio.Equipamiento;
using UCD.Dominio.Excepciones;
using UCD.Dominio.Usuarios;

namespace UCD.Dominio.Historial;

public class MovimientoDeUnidad : Movimiento
{
    public UnidadFisica Unidad { get; private set; }

    public MovimientoDeUnidad(DateTime fechaHora, TipoMovimiento tipo, Usuario solicitante, Usuario? resolutor, UnidadFisica unidad)
        : base(fechaHora, tipo, solicitante, resolutor)
    {
        Unidad = unidad;
        ValidarUnidad();
    }

    private void ValidarUnidad()
    {
        if (Unidad is null)
        {
            throw new MovimientoInvalidoExcepcion("El movimiento debe tener una unidad involucrada");
        }
    }
}
