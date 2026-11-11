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
        if (contexto.Entry(catalogo).State == EntityState.Detached)
        {
            contexto.Catalogos.Update(catalogo);
        }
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
        return TodasLasUnidades().Any(unidad => unidad.Identificacion.ToLower() == identificacion.ToLower());
    }

    public bool ExisteNumeroSerie(string numeroSerie)
    {
        return TodasLasUnidades().Any(unidad => unidad.NumeroSerie != null &&
                                                unidad.NumeroSerie.ToLower() == numeroSerie.ToLower());
    }

    private IQueryable<UnidadFisica> TodasLasUnidades()
    {
        return contexto.Set<UnidadFisica>();
    }

    private IQueryable<Catalogo> CatalogosNoEliminados()
    {
        return contexto.Catalogos
            .Include(catalogo => catalogo.TiposEquipamiento)
            .ThenInclude(tipo => tipo.UnidadesFisicas)
            .Where(catalogo => !catalogo.EstaEliminado);
    }
}
