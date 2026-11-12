using UCD.Dominio.Historial;

namespace UCD.Persistencia.Historial;

public class RepositorioMovimientosBaseDeDatos : IRepositorioMovimientos
{
    public RepositorioMovimientosBaseDeDatos(ContextoUCD contexto)
    {
    }

    public void Agregar(Movimiento movimiento)
    {
        throw new NotImplementedException();
    }

    public IReadOnlyList<Movimiento> ObtenerTodos()
    {
        throw new NotImplementedException();
    }
}
