using UCD.Dominio.Equipamiento;
using UCD.Dominio.Historial;

namespace UCD.Servicios.Tests.Fakes;

internal class RepositorioMovimientosFake : IRepositorioMovimientos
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
}
