using UCD.Dominio.Equipamiento;
using UCD.Dominio.Excepciones;
using UCD.Dominio.Usuarios;
using UCD.Dominio.Usuarios.Tipos;

namespace UCD.Servicios.Equipamiento;

public class ServicioConsultaCatalogo
{
    private readonly IRepositorioCatalogo repositorio;

    public ServicioConsultaCatalogo(IRepositorioCatalogo repositorio)
    {
        ValidarRepositorioNoNulo(repositorio);

        this.repositorio = repositorio;
    }

    public IReadOnlyList<TipoEquipamiento> Consultar(Usuario usuario, FiltroCatalogo filtro)
    {
        ValidarUsuarioNoNulo(usuario);
        ValidarPermiso(usuario);

        Catalogo catalogo = repositorio.Obtener();
        return catalogo.TiposEquipamiento
            .Where(tipoEquipamiento => filtro.Cumple(tipoEquipamiento))
            .ToList();
    }

    private static void ValidarRepositorioNoNulo(IRepositorioCatalogo repositorio)
    {
        if (repositorio is null)
        {
            throw new RepositorioNuloExcepcion("El repositorio es obligatorio");
        }
    }

    private static void ValidarUsuarioNoNulo(Usuario usuario)
    {
        if (usuario is null)
        {
            throw new UsuarioNuloExcepcion("El usuario no puede ser nulo");
        }
    }


    private static void ValidarPermiso(Usuario usuario)
    {
        if (!usuario.TienePermiso(Permiso.ConsultarCatalogo))
        {
            throw new UsuarioNoAutorizadoExcepcion("El usuario no tiene permisos para consultar el catálogo");
        }
    }
}
