using UCD.Dominio.Historial;

namespace UCD.Persistencia.Historial;

public class RepositorioMovimientosEnMemoria : IRepositorioMovimientos
{
    private readonly List<Movimiento> movimientos = [];

    public void Agregar(Movimiento movimiento)
    {
        movimientos.Add(movimiento);
    }

    public IReadOnlyList<Movimiento> ObtenerTodos()
    {
        return movimientos.AsReadOnly();
    }
}
