using UCD.Dominio.Devoluciones;

namespace UCD.Servicios.Tests.Fakes;

internal class RepositorioDevolucionesFake : IRepositorioDevoluciones
{
    private readonly List<Devolucion> devoluciones = [];
    private readonly RepositorioPrestamosFake? repositorioPrestamos;

    public bool PrestamoActualizadoAntesDeAgregar { get; private set; }

    public RepositorioDevolucionesFake()
    {
    }

    public RepositorioDevolucionesFake(RepositorioPrestamosFake repositorioPrestamos)
    {
        this.repositorioPrestamos = repositorioPrestamos;
    }

    public void Agregar(Devolucion devolucion)
    {
        PrestamoActualizadoAntesDeAgregar = repositorioPrestamos?.Actualizados.Contains(devolucion.Prestamo) == true;
        devoluciones.Add(devolucion);
    }

    public IReadOnlyList<Devolucion> ObtenerTodas()
    {
        return devoluciones;
    }

    public IReadOnlyList<Devolucion> ObtenerEntre(DateTime desde, DateTime hasta)
    {
        return devoluciones
            .Where(devolucion => devolucion.FechaHora.Date >= desde.Date && devolucion.FechaHora.Date <= hasta.Date)
            .ToList();
    }
}
