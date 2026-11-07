using UCD.Dominio.Excepciones;
using UCD.Dominio.Prestamos;
using UCD.Dominio.Usuarios;

namespace UCD.Dominio.Historial;

public abstract class MovimientoConResolutor : Movimiento
{
    protected MovimientoConResolutor(DateTime fechaHora, TipoMovimiento tipo, Usuario solicitante, Usuario resolutor)
        : base(fechaHora, tipo, solicitante, resolutor)
    {
        ValidarResolutor(resolutor);
    }

    protected MovimientoConResolutor(DateTime fechaHora, TipoMovimiento tipo, Prestamo prestamo, Usuario resolutor)
        : base(fechaHora, tipo, prestamo, resolutor)
    {
        ValidarResolutor(resolutor);
    }

    private void ValidarResolutor(Usuario resolutor)
    {
        if (resolutor is null)
        {
            throw new ResolutorNuloExcepcion("El movimiento debe tener el usuario que aprobó o rechazó");
        }
    }
}
