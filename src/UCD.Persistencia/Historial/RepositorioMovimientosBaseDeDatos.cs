using UCD.Dominio.Historial;

namespace UCD.Persistencia.Historial;

public class RepositorioMovimientosBaseDeDatos : IRepositorioMovimientos
{
    private readonly ContextoUCD contexto;

    public RepositorioMovimientosBaseDeDatos(ContextoUCD contexto)
    {
        this.contexto = contexto;
    }

    public void Agregar(Movimiento movimiento)
    {
        contexto.Movimientos.Add(movimiento);
        contexto.SaveChanges();
    }

    public IReadOnlyList<Movimiento> ObtenerTodos()
    {
        return contexto.Movimientos.ToList();
    }
}
