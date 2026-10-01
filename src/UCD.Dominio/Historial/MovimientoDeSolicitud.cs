using UCD.Dominio.Usuarios;

namespace UCD.Dominio.Historial;

public class MovimientoDeSolicitud : Movimiento
{
    public MovimientoDeSolicitud(DateTime fechaHora, TipoMovimiento tipo, Usuario solicitante, Usuario? resolutor)
        : base(fechaHora, tipo, solicitante, resolutor)
    {
    }
}
