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
        throw new NotImplementedException();
    }

    public IReadOnlyList<Catalogo> ObtenerNoEliminados()
    {
        return contexto.Catalogos
            .Include(catalogo => catalogo.TiposEquipamiento)
            .ThenInclude(tipo => tipo.UnidadesFisicas)
            .Where(catalogo => !catalogo.EstaEliminado).ToList();
    }

    public Catalogo? ObtenerPorId(int id)
    {
        return contexto.Catalogos
            .Include(catalogo => catalogo.TiposEquipamiento)
            .ThenInclude(tipo => tipo.UnidadesFisicas)
            .FirstOrDefault(catalogo => catalogo.Id == id && !catalogo.EstaEliminado);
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
