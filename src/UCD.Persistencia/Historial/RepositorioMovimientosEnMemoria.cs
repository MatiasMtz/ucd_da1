using UCD.Dominio.Historial;
using UCD.Dominio.Equipamiento;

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

    public IReadOnlyList<Movimiento> ObtenerDelCatalogo(Catalogo catalogo)
    {
        throw new NotImplementedException();
    }

    public IReadOnlyList<Movimiento> ObtenerEntre(DateTime desde, DateTime hasta)
    {
        throw new NotImplementedException();
    }
}
