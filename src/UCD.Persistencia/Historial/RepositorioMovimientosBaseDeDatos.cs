using UCD.Dominio.Historial;
using UCD.Dominio.Equipamiento;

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

    public IReadOnlyList<Movimiento> ObtenerDelCatalogo(Catalogo catalogo)
    {
        throw new NotImplementedException();
    }
}
