using UCD.Dominio.Equipamiento;

namespace UCD.Persistencia.Equipamiento;

public class RepositorioCatalogoEnMemoria : IRepositorioCatalogo
{
    private Catalogo catalogo;
    private readonly List<Catalogo> catalogos = [];

    public RepositorioCatalogoEnMemoria(Catalogo catalogoInicial)
    {
        ArgumentNullException.ThrowIfNull(catalogoInicial);
        catalogo = catalogoInicial;
        catalogos.Add(catalogoInicial);
    }

    public void Agregar(Catalogo catalogo)
    {
        catalogos.Add(catalogo);
    }

    public IReadOnlyList<Catalogo> ObtenerNoEliminados()
    {
        return catalogos.Where(catalogo => !catalogo.EstaEliminado).ToList();
    }

    public void Guardar(Catalogo catalogo) => this.catalogo = catalogo;

    public Catalogo Obtener() => this.catalogo;

    public void Actualizar(Catalogo catalogo)
    {
    }

    public Catalogo? ObtenerPorId(int id)
    {
        return ObtenerNoEliminados().FirstOrDefault(catalogo => catalogo.Id == id);
    }

    public bool ExisteNombre(string nombre)
    {
        return ObtenerNoEliminados()
            .Any(catalogo => string.Equals(catalogo.Nombre, nombre, StringComparison.OrdinalIgnoreCase));
    }

    public bool ExisteIdentificacion(string identificacion)
    {
        return catalogos
            .SelectMany(catalogo => catalogo.TiposEquipamiento)
            .SelectMany(tipo => tipo.UnidadesFisicas)
            .Any(unidad => unidad.Identificacion == identificacion);
    }

    public bool ExisteNumeroSerie(string numeroSerie)
    {
        return catalogos
            .SelectMany(catalogo => catalogo.TiposEquipamiento)
            .SelectMany(tipo => tipo.UnidadesFisicas)
            .Any(unidad => string.Equals(unidad.NumeroSerie, numeroSerie, StringComparison.OrdinalIgnoreCase));
    }
}
