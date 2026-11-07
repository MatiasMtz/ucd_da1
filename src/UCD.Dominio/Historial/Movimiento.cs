using UCD.Dominio.Excepciones;
using UCD.Dominio.Usuarios;
using UCD.Dominio.Prestamos;

namespace UCD.Dominio.Historial;

public abstract class Movimiento
{
    public DateTime FechaHora { get; }
    public TipoMovimiento Tipo { get; }
    public Usuario Solicitante { get; }
    public Usuario? Resolutor { get; }
    public Prestamo Prestamo { get; } = null!;

    protected Movimiento(DateTime fechaHora, TipoMovimiento tipo, Usuario solicitante, Usuario? resolutor)
    {
        ValidarFechaHora(fechaHora);
        ValidarSolicitante(solicitante);
        FechaHora = fechaHora;
        Tipo = tipo;
        Solicitante = solicitante;
        Resolutor = resolutor;
    }

    protected Movimiento(DateTime fechaHora, TipoMovimiento tipo, Prestamo prestamo, Usuario? resolutor)
    {
        ValidarFechaHora(fechaHora);
        ValidarPrestamo(prestamo);
        FechaHora = fechaHora;
        Tipo = tipo;
        Prestamo = prestamo;
        Solicitante = prestamo.Solicitante;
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

    private void ValidarPrestamo(Prestamo prestamo)
    {
        if (prestamo is null)
        {
            throw new PrestamoNuloExcepcion("El movimiento debe pertenecer a un préstamo");
        }
    }
}
