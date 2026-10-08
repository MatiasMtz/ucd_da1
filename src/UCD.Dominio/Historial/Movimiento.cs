using UCD.Dominio.Excepciones;
using UCD.Dominio.Usuarios;

namespace UCD.Dominio.Historial;

public abstract class Movimiento
{
    public DateTime FechaHora { get; }
    public TipoMovimiento Tipo { get; }
    public Usuario Solicitante { get; }
    public Usuario? Resolutor { get; }

    protected Movimiento(DateTime fechaHora, TipoMovimiento tipo, Usuario solicitante, Usuario? resolutor)
    {
        ValidarFechaHora(fechaHora);
        ValidarSolicitante(solicitante);
        FechaHora = fechaHora;
        Tipo = tipo;
        Solicitante = solicitante;
        Resolutor = resolutor;
    }

    private void ValidarFechaHora(DateTime fechaHora)
    {
        if (fechaHora == default)
        {
            throw new FechaMovimientoInvalidaExcepcion("El movimiento debe tener fecha y hora");
        }
    }

    private void ValidarSolicitante(Usuario solicitante)
    {
        if (solicitante is null)
        {
            throw new SolicitanteNuloExcepcion("El movimiento debe tener un usuario solicitante");
        }
    }
}
