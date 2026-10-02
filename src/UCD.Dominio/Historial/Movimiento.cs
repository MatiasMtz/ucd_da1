using UCD.Dominio.Excepciones;
using UCD.Dominio.Usuarios;

namespace UCD.Dominio.Historial;

public abstract class Movimiento
{
    public DateTime FechaHora { get; private set; }
    public TipoMovimiento Tipo { get; private set; }
    public Usuario Solicitante { get; private set; }
    public Usuario? Resolutor { get; private set; }

    protected Movimiento(DateTime fechaHora, TipoMovimiento tipo, Usuario solicitante, Usuario? resolutor)
    {
        ValidarFechaHora(fechaHora);
        FechaHora = fechaHora;
        Tipo = tipo;
        Solicitante = solicitante;
        Resolutor = resolutor;
        ValidarSolicitante();
    }

    private void ValidarFechaHora(DateTime fechaHora)
    {
        if (fechaHora == default)
        {
            throw new FechaMovimientoInvalidaExcepcion("El movimiento debe tener fecha y hora");
        }
    }

    private void ValidarSolicitante()
    {
        if (Solicitante is null)
        {
            throw new SolicitanteNuloExcepcion("El movimiento debe tener un usuario solicitante");
        }
    }
}
