using UCD.Dominio.Equipamiento;
using UCD.Dominio.Excepciones;
using UCD.Dominio.Usuarios;
using UCD.Dominio.Usuarios.Tipos;
using UCD.Servicios.Excepciones;

namespace UCD.Servicios.Equipamiento;

public class ServicioConsultaCatalogo : IServicioConsultaCatalogo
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
        ValidarFiltroNoNulo(filtro);
        ValidarPermiso(usuario, Permiso.ConsultarCatalogo);

        Catalogo catalogo = repositorio.Obtener();
        return catalogo.TiposEquipamiento
            .Where(tipoEquipamiento => filtro.Cumple(tipoEquipamiento))
            .Where(tipoEquipamiento => EsVisiblePara(usuario, tipoEquipamiento))
            .ToList();
    }

    public IReadOnlyList<TipoEquipamiento> Consultar(Usuario usuario, Catalogo catalogo, FiltroCatalogo filtro)
    {
        ValidarCatalogoNoNulo(catalogo);
        ValidarUsuarioNoNulo(usuario);
        ValidarFiltroNoNulo(filtro);
        ValidarPermiso(usuario, Permiso.ConsultarCatalogo);

        return catalogo.TiposEquipamiento
            .Where(tipoEquipamiento => filtro.Cumple(tipoEquipamiento))
            .Where(tipoEquipamiento => EsVisiblePara(usuario, tipoEquipamiento))
            .ToList();
    }


    public IReadOnlyList<UnidadFisica> ConsultarUnidadesDisponibles(Usuario usuario,
        TipoEquipamiento tipoEquipamiento)
    {
        ValidarUsuarioNoNulo(usuario);
        ValidarTipoEquipamientoNoNulo(tipoEquipamiento);
        ValidarPermiso(usuario, Permiso.ConsultarEquipamientoDisponible);

        return tipoEquipamiento.UnidadesFisicasEn(EstadoUnidadFisica.Disponible);
    }

    private void ValidarCatalogoNoNulo(Catalogo catalogo)
    {
        if (catalogo is null)
        {
            throw new CatalogoNuloExcepcion("El catalogo es obligatorio");
        }
    }

    private void ValidarRepositorioNoNulo(IRepositorioCatalogo repositorio)
    {
        if (repositorio is null)
        {
            throw new RepositorioNuloExcepcion("El repositorio es obligatorio");
        }
    }

    private void ValidarUsuarioNoNulo(Usuario usuario)
    {
        if (usuario is null)
        {
            throw new UsuarioNuloExcepcion("El usuario es obligatorio");
        }
    }

    private void ValidarPermiso(Usuario usuario, Permiso permiso)
    {
        if (!usuario.TienePermiso(permiso))
        {
            throw new UsuarioNoAutorizadoExcepcion("El usuario no tiene permisos");
        }
    }

    private void ValidarFiltroNoNulo(FiltroCatalogo filtro)
    {
        if (filtro is null)
        {
            throw new FiltroNuloExcepcion("El filtro es obligatorio");
        }
    }

    private void ValidarTipoEquipamientoNoNulo(TipoEquipamiento tipoEquipamiento)
    {
        if (tipoEquipamiento is null)
        {
            throw new TipoEquipamientoNuloExcepcion("El tipo de equipamiento es obligatorio");
        }
    }

    private bool EsVisiblePara(Usuario usuario, TipoEquipamiento tipoEquipamiento)
    {
        return tipoEquipamiento.EstaActivo() || usuario.TienePermiso(Permiso.GestionarTiposEquipamiento);
    }
}
