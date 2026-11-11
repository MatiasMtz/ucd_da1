using UCD.Dominio.Equipamiento;

namespace UCD.Persistencia.Equipamiento;

public class RepositorioCatalogoBaseDeDatos : IRepositorioCatalogo
{
    public RepositorioCatalogoBaseDeDatos(ContextoUCD contexto)
    {
    }

    public void Agregar(Catalogo catalogo)
    {
        throw new NotImplementedException();
    }

    public void Actualizar(Catalogo catalogo)
    {
        throw new NotImplementedException();
    }

    public IReadOnlyList<Catalogo> ObtenerNoEliminados()
    {
        throw new NotImplementedException();
    }

    public Catalogo? ObtenerPorId(int id)
    {
        throw new NotImplementedException();
    }

    public bool ExisteNombre(string nombre)
    {
        throw new NotImplementedException();
    }

    public bool ExisteIdentificacion(string identificacion)
    {
        throw new NotImplementedException();
    }

    public bool ExisteNumeroSerie(string numeroSerie)
    {
        throw new NotImplementedException();
    }
}
