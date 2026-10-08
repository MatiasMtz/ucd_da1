using UCD.Dominio.Devoluciones;

namespace UCD.Persistencia.Devoluciones;

public class RepositorioDevolucionesEnMemoria : IRepositorioDevoluciones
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
