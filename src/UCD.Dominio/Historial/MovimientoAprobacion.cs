using UCD.Dominio.Excepciones;
using UCD.Dominio.Usuarios;

namespace UCD.Dominio.Historial;

public class MovimientoAprobacion : Movimiento
{
    public MovimientoAprobacion(DateTime fechaHora, Usuario solicitante, Usuario resolutor)
        : base(fechaHora, TipoMovimiento.Aprobacion, solicitante, resolutor)
    {
        ValidarResolutor(resolutor);
    }

    private void ValidarResolutor(Usuario resolutor)
    {
        if (resolutor is null)
        {
            throw new ResolutorNuloExcepcion("La aprobación debe tener el usuario que la aprobó");
        }
    }
}
