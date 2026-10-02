using UCD.Dominio.Usuarios;

namespace UCD.Dominio.Historial;

public class MovimientoAprobacion : MovimientoConResolutor
{
    public MovimientoAprobacion(DateTime fechaHora, Usuario solicitante, Usuario resolutor)
        : base(fechaHora, TipoMovimiento.Aprobacion, solicitante, resolutor)
    {
    }
}
