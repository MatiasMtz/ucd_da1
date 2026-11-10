using UCD.Dominio.Equipamiento;

namespace UCD.Persistencia.Equipamiento;

public class RepositorioCatalogoEnMemoria : IRepositorioCatalogo
{
    private Catalogo catalogo;

    public RepositorioCatalogoEnMemoria(Catalogo catalogoInicial)
    {
        ArgumentNullException.ThrowIfNull(catalogoInicial);
        catalogo = catalogoInicial;
    }

    public void Guardar(Catalogo catalogo) => this.catalogo = catalogo;

    public Catalogo Obtener() => this.catalogo;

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
