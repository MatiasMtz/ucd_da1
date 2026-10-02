using UCD.Dominio.Usuarios;

namespace UCD.Dominio.Historial;

public class MovimientoRechazo : MovimientoConResolutor
{
    public MovimientoRechazo(DateTime fechaHora, Usuario solicitante, Usuario resolutor)
        : base(fechaHora, TipoMovimiento.Rechazo, solicitante, resolutor)
    {
    }
}
