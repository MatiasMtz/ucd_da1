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
        ValidarPermiso(usuario, Permiso.ConsultarCatalogo);

        Catalogo catalogo = repositorio.Obtener();
        return catalogo.TiposEquipamiento
            .Where(tipoEquipamiento => filtro.Cumple(tipoEquipamiento))
            .Where(tipoEquipamiento => EsVisiblePara(usuario, tipoEquipamiento))
            .ToList();
    }

    public IReadOnlyList<UnidadFisica> ConsultarUnidadesDisponibles(Usuario usuario,
        TipoEquipamiento tipoEquipamiento)
    {
        ValidarUsuarioNoNulo(usuario);
        ValidarPermiso(usuario, Permiso.ConsultarEquipamientoDisponible);

        return tipoEquipamiento.UnidadesFisicasEn(EstadoUnidadFisica.Disponible);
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
            throw new UsuarioNuloExcepcion("El usuario es obligatorio");
        }
    }

    private static void ValidarPermiso(Usuario usuario, Permiso permiso)
    {
        if (!usuario.TienePermiso(permiso))
        {
            throw new UsuarioNoAutorizadoExcepcion("El usuario no tiene permisos");
        }
    }

    private bool EsVisiblePara(Usuario usuario, TipoEquipamiento tipoEquipamiento)
    {
        return tipoEquipamiento.EstaActivo() || usuario.TienePermiso(Permiso.GestionarTiposEquipamiento);
    }
}
