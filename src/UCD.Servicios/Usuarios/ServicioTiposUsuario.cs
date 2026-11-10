using UCD.Dominio.Usuarios;
using UCD.Dominio.Usuarios.Tipos;
using UCD.Servicios.Excepciones;

namespace UCD.Servicios.Usuarios;

public class ServicioTiposUsuario : IServicioTiposUsuario
{
    private readonly IRepositorioTiposUsuario repositorio;

    public ServicioTiposUsuario(IRepositorioTiposUsuario repositorio)
    {
        ValidarRepositorioNoNulo(repositorio);

        this.repositorio = repositorio;
    }

    private void ValidarRepositorioNoNulo(IRepositorioTiposUsuario repositorio)
    {
        if (repositorio is null)
        {
            throw new RepositorioNuloExcepcion("El repositorio es obligatorio");
        }
    }

    public IReadOnlyList<TipoUsuario> ObtenerTipos(Usuario solicitante)
    {
        ValidarPuedeModificarTipos(solicitante);
        return repositorio.ObtenerTodos();
    }

    public void ActualizarDescripcion(Usuario solicitante, TipoUsuario tipo, string descripcion)
    {
        ValidarPuedeModificarTipos(solicitante);
        tipo.ActualizarDescripcion(descripcion);
        repositorio.Actualizar(tipo);
    }

    public void ActualizarImagen(Usuario solicitante, TipoUsuario tipo, string imagen)
    {
        ValidarPuedeModificarTipos(solicitante);
        tipo.ActualizarImagen(imagen);
        repositorio.Actualizar(tipo);
    }

    public void ActualizarTopes(Usuario solicitante, TipoUsuario tipo, int maxUnidadesPorCatalogo, int maxPrestamosConcurrentes)
    {
        ValidarPuedeModificarTipos(solicitante);
        tipo.ActualizarTopes(maxUnidadesPorCatalogo, maxPrestamosConcurrentes);
        repositorio.Actualizar(tipo);
    }

    private void ValidarPuedeModificarTipos(Usuario solicitante)
    {
        if (solicitante is null)
        {
            throw new UsuarioNuloExcepcion("El usuario que realiza la operación es obligatorio");
        }

        if (!solicitante.TienePermiso(Permiso.ModificarTiposUsuario))
        {
            throw new UsuarioNoAutorizadoExcepcion("El usuario no tiene permiso para modificar tipos de usuario");
        }
    }
}
