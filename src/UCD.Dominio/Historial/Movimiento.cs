using UCD.Dominio.Equipamiento;
using UCD.Dominio.Usuarios;

namespace UCD.Dominio.Historial;

public class Movimiento
{
    public DateTime FechaHora { get; }
    public TipoMovimiento Tipo { get; }

    public Movimiento(DateTime fechaHora, TipoMovimiento tipo, Usuario solicitante, Usuario? resolutor, UnidadFisica unidad)
    {
        FechaHora = fechaHora;
        Tipo = tipo;
    }
}
