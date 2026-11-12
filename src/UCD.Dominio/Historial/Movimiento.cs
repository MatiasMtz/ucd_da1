using UCD.Dominio.Equipamiento;
using UCD.Dominio.Excepciones;
using UCD.Dominio.Usuarios;
using UCD.Dominio.Prestamos;

namespace UCD.Dominio.Historial;

public abstract class Movimiento
{
    public int Id { get; private set; }
    public DateTime FechaHora { get; }
    public TipoMovimiento Tipo { get; }
    public Usuario Solicitante => Prestamo.Solicitante;
    public Usuario? Resolutor { get; }
    public Prestamo Prestamo { get; }
    public Catalogo? Catalogo => Prestamo.Catalogo;

    protected Movimiento()
    {
        Prestamo = null!;
    }

    protected Movimiento(DateTime fechaHora, TipoMovimiento tipo, Prestamo prestamo, Usuario? resolutor)
    {
        ValidarFechaHora(fechaHora);
        ValidarPrestamo(prestamo);
        FechaHora = fechaHora;
        Tipo = tipo;
        Prestamo = prestamo;
        Resolutor = resolutor;
    }

    private void ValidarFechaHora(DateTime fechaHora)
    {
        if (fechaHora == default)
        {
            throw new FechaMovimientoInvalidaExcepcion("El movimiento debe tener fecha y hora");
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
