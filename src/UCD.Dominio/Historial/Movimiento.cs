using UCD.Dominio.Equipamiento;
using UCD.Dominio.Excepciones;
using UCD.Dominio.Usuarios;

namespace UCD.Dominio.Historial;

public class Movimiento
{
    public DateTime FechaHora { get; }
    public TipoMovimiento Tipo { get; }
    public Usuario Solicitante { get; }
    public Usuario? Resolutor { get; }
    public UnidadFisica Unidad { get; }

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
