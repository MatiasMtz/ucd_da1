using UCD.Dominio.Excepciones;
using UCD.Dominio.Usuarios;

namespace UCD.Dominio.Historial;

public class MovimientoRechazo : Movimiento
{
    public MovimientoRechazo(DateTime fechaHora, Usuario solicitante, Usuario resolutor)
        : base(fechaHora, TipoMovimiento.Rechazo, solicitante, resolutor)
    {
        ValidarResolutor(resolutor);
    }

    private void ValidarResolutor(Usuario resolutor)
    {
        if (resolutor is null)
        {
            throw new ResolutorNuloExcepcion("El rechazo debe tener el usuario que lo rechazó");
        }
    }
}
