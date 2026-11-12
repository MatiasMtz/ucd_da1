using UCD.Dominio.Excepciones;
using UCD.Dominio.Equipamiento;
using UCD.Dominio.Historial;
using UCD.Dominio.Usuarios;
using UCD.Dominio.Usuarios.Tipos;
using UCD.Servicios.Excepciones;

namespace UCD.Servicios.Historial;

public class ServicioHistorial : IServicioHistorial
{
    private readonly IRepositorioMovimientos repositorio;

    public ServicioHistorial(IRepositorioMovimientos repositorio)
    {
        ValidarRepositorioNoNulo(repositorio);

        this.repositorio = repositorio;
    }

    public IReadOnlyList<Movimiento> Consultar(Usuario usuario)
    {
        ValidarUsuarioNoNulo(usuario);
        ValidarPermisoDeHistorial(usuario);

        return repositorio.ObtenerTodos()
            .OrderByDescending(movimiento => movimiento.FechaHora)
            .ToList();
    }

    public IReadOnlyList<Movimiento> ConsultarDelCatalogo(Usuario usuario, Catalogo catalogo)
    {
        ValidarUsuarioNoNulo(usuario);
        ValidarPermisoDeHistorial(usuario);
        ValidarCatalogoNoNulo(catalogo);
        ValidarCatalogoNoEliminado(catalogo);

        return repositorio.ObtenerDelCatalogo(catalogo);
    }

    private void ValidarUsuarioNoNulo(Usuario usuario)
    {
        if (usuario is null)
        {
            throw new UsuarioNuloExcepcion("El usuario es obligatorio");
        }
    }

    private void ValidarPermisoDeHistorial(Usuario usuario)
    {
        if (!usuario.TienePermiso(Permiso.ConsultarHistorico))
        {
            throw new UsuarioNoAutorizadoExcepcion("El usuario no tiene permiso para consultar el historial");
        }
    }

    private void ValidarCatalogoNoNulo(Catalogo catalogo)
    {
        if (catalogo is null)
        {
            throw new CatalogoNuloExcepcion("El catálogo es obligatorio");
        }
    }

    private void ValidarCatalogoNoEliminado(Catalogo catalogo)
    {
        if (catalogo.EstaEliminado)
        {
            throw new CatalogoEliminadoExcepcion("No se puede consultar el historial de un catálogo eliminado");
        }
    }

    private void ValidarRepositorioNoNulo(IRepositorioMovimientos repositorio)
    {
        if (repositorio is null)
        {
            throw new RepositorioNuloExcepcion("El repositorio es obligatorio");
        }
    }
}
