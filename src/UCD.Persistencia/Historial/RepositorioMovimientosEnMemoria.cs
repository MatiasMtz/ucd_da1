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
        return movimientos
            .Where(movimiento => movimiento.Catalogo == catalogo)
            .OrderByDescending(movimiento => movimiento.FechaHora)
            .ToList();
    }

    public IReadOnlyList<Movimiento> ObtenerEntre(DateTime desde, DateTime hasta)
    {
        return movimientos
            .Where(movimiento => movimiento.FechaHora.Date >= desde.Date && movimiento.FechaHora.Date <= hasta.Date)
            .ToList();
    }
}
