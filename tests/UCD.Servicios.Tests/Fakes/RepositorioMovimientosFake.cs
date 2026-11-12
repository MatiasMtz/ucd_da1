using UCD.Dominio.Equipamiento;
using UCD.Dominio.Historial;

namespace UCD.Servicios.Tests.Fakes;

internal class RepositorioMovimientosFake : IRepositorioMovimientos
{
    private readonly List<Movimiento> movimientos = [];
    private readonly RepositorioPrestamosFake? repositorioPrestamos;

    public bool PrestamoGuardadoAntesDeCadaMovimiento { get; private set; } = true;

    public bool PrestamoActualizadoAntesDeCadaResolucion { get; private set; } = true;

    public RepositorioMovimientosFake()
    {
    }

    public RepositorioMovimientosFake(RepositorioPrestamosFake repositorioPrestamos)
    {
        this.repositorioPrestamos = repositorioPrestamos;
    }

    public void Agregar(Movimiento movimiento)
    {
        if (repositorioPrestamos?.ObtenerDeSolicitante(movimiento.Solicitante).Contains(movimiento.Prestamo) == false)
        {
            PrestamoGuardadoAntesDeCadaMovimiento = false;
        }

        if (repositorioPrestamos is not null && movimiento is not MovimientoSolicitud
                                              && !repositorioPrestamos.Actualizados.Contains(movimiento.Prestamo))
        {
            PrestamoActualizadoAntesDeCadaResolucion = false;
        }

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
