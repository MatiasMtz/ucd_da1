using UCD.Dominio.Equipamiento;

namespace UCD.Servicios.Tests.Fakes;

internal class RepositorioCatalogoFake : IRepositorioCatalogo
{
    private readonly List<Catalogo> catalogos = [];
    private readonly List<Catalogo> catalogosActualizados = [];

    public IReadOnlyList<Catalogo> CatalogosActualizados => catalogosActualizados;

    public void Agregar(Catalogo catalogo)
    {
        catalogos.Add(catalogo);
    }

    public void Actualizar(Catalogo catalogo)
    {
        catalogosActualizados.Add(catalogo);
    }

    public IReadOnlyList<Catalogo> ObtenerNoEliminados()
    {
        return catalogos.Where(catalogo => !catalogo.EstaEliminado).ToList();
    }

    public Catalogo? ObtenerPorId(int id)
    {
        return catalogos.FirstOrDefault(catalogo => catalogo.Id == id && !catalogo.EstaEliminado);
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
