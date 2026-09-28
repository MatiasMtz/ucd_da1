using UCD.Dominio.Equipamiento;
using UCD.Dominio.Excepciones;
using UCD.Dominio.Usuarios;

namespace UCD.Dominio.Historial;

public class Movimiento
{
    public DateTime FechaHora { get; private set; }
    public TipoMovimiento Tipo { get; private set; }
    public Usuario Solicitante { get; private set; }
    public Usuario? Resolutor { get; private set; }
    public UnidadFisica Unidad { get; private set; }

    public Movimiento(DateTime fechaHora, TipoMovimiento tipo, Usuario solicitante, Usuario? resolutor, UnidadFisica unidad)
    {
        FechaHora = fechaHora;
        Tipo = tipo;
        Solicitante = solicitante;
        Resolutor = resolutor;
        Unidad = unidad;
        ValidarSolicitante();
        ValidarUnidad();
    }

    private void ValidarSolicitante()
    {
        if (Solicitante is null)
        {
            throw new MovimientoInvalidoExcepcion("El movimiento debe tener un usuario solicitante");
        }
    }

    private void ValidarUnidad()
    {
        if (Unidad is null)
        {
            throw new MovimientoInvalidoExcepcion("El movimiento debe tener una unidad involucrada");
        }
    }
}
