using Microsoft.EntityFrameworkCore;
using UCD.Dominio.Equipamiento;

namespace UCD.Persistencia.Equipamiento;

public class RepositorioCatalogoBaseDeDatos : IRepositorioCatalogo
{
    private readonly ContextoUCD contexto;

    public RepositorioCatalogoBaseDeDatos(ContextoUCD contexto)
    {
        this.contexto = contexto;
    }

    public void Agregar(Catalogo catalogo)
    {
        contexto.Catalogos.Add(catalogo);
        contexto.SaveChanges();
    }

    public void Actualizar(Catalogo catalogo)
    {
        contexto.Catalogos.Update(catalogo);
        contexto.SaveChanges();
    }

    public IReadOnlyList<Catalogo> ObtenerNoEliminados()
    {
        return CatalogosNoEliminados().ToList();
    }

    public Catalogo? ObtenerPorId(int id)
    {
        return CatalogosNoEliminados().FirstOrDefault(catalogo => catalogo.Id == id);
    }

    public bool ExisteNombre(string nombre)
    {
        return CatalogosNoEliminados().Any(catalogo => catalogo.Nombre.ToLower() == nombre.ToLower());
    }

    public bool ExisteIdentificacion(string identificacion)
    {
        return contexto.Set<UnidadFisica>().Any(unidad => unidad.Identificacion == identificacion);
    }

    public bool ExisteNumeroSerie(string numeroSerie)
    {
        return contexto.Set<UnidadFisica>().Any(unidad => unidad.NumeroSerie != null && unidad.NumeroSerie.ToLower() == numeroSerie.ToLower());
    }

    private IQueryable<Catalogo> CatalogosNoEliminados()
    {
        return contexto.Catalogos
            .Include(catalogo => catalogo.TiposEquipamiento)
            .ThenInclude(tipo => tipo.UnidadesFisicas)
            .Where(catalogo => !catalogo.EstaEliminado);
    }
}
