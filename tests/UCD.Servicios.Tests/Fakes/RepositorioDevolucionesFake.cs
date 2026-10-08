using UCD.Dominio.Devoluciones;

namespace UCD.Servicios.Tests.Fakes;

internal class RepositorioDevolucionesFake : IRepositorioDevoluciones
{
    private readonly List<Devolucion> devoluciones = [];

    public void Agregar(Devolucion devolucion)
    {
        devoluciones.Add(devolucion);
    }

    public IReadOnlyList<Devolucion> ObtenerTodas()
    {
        return devoluciones;
    }
}
