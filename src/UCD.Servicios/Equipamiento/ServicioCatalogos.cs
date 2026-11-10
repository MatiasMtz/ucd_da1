using UCD.Dominio.Equipamiento;
using UCD.Dominio.Usuarios;
using UCD.Servicios.Excepciones;

namespace UCD.Servicios.Equipamiento;

public class ServicioCatalogos : IServicioCatalogos
{
    private readonly IRepositorioCatalogo repositorio;

    public ServicioCatalogos(IRepositorioCatalogo repositorio)
    {
        ValidarRepositorioNoNulo(repositorio);

        this.repositorio = repositorio;
    }

    public IReadOnlyList<Catalogo> Listar(Usuario solicitante)
    {
        return repositorio.ObtenerNoEliminados();
    }

    private void ValidarRepositorioNoNulo(IRepositorioCatalogo repositorio)
    {
        if (repositorio is null)
        {
            throw new RepositorioNuloExcepcion("El repositorio es obligatorio");
        }
    }
}
