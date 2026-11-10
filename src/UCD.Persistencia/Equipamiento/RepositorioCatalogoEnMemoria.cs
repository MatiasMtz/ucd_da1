using UCD.Dominio.Equipamiento;
using UCD.Dominio.Excepciones;

namespace UCD.Persistencia.Equipamiento;

public class RepositorioCatalogoEnMemoria : IRepositorioCatalogo
{
    private readonly List<Catalogo> catalogos = [];

    public RepositorioCatalogoEnMemoria(Catalogo catalogoInicial)
    {
        ValidarCatalogoInicialNoNulo(catalogoInicial);
        catalogos.Add(catalogoInicial);
    }

    private void ValidarCatalogoInicialNoNulo(Catalogo catalogoInicial)
    {
        if (catalogoInicial is null)
        {
            throw new DatosInvalidosExcepcion("El catálogo inicial es obligatorio");
        }
    }

    public void Agregar(Catalogo catalogo)
    {
        catalogos.Add(catalogo);
    }

    public IReadOnlyList<Catalogo> ObtenerNoEliminados()
    {
        return catalogos.Where(catalogo => !catalogo.EstaEliminado).ToList();
    }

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
        return TodasLasUnidades().Any(unidad => unidad.Identificacion == identificacion);
    }

    public bool ExisteNumeroSerie(string numeroSerie)
    {
        return TodasLasUnidades()
            .Any(unidad => string.Equals(unidad.NumeroSerie, numeroSerie, StringComparison.OrdinalIgnoreCase));
    }

    private IEnumerable<UnidadFisica> TodasLasUnidades()
    {
        return catalogos
            .SelectMany(catalogo => catalogo.TiposEquipamiento)
            .SelectMany(tipo => tipo.UnidadesFisicas);
    }
}
