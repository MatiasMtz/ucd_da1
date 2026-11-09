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
        Modificar(solicitante, tipo, tipoAModificar => tipoAModificar.ActualizarDescripcion(descripcion));
    }

    public void ActualizarImagen(Usuario solicitante, TipoUsuario tipo, string imagen)
    {
        Modificar(solicitante, tipo, tipoAModificar => tipoAModificar.ActualizarImagen(imagen));
    }

    public void ActualizarTopes(Usuario solicitante, TipoUsuario tipo, int maxUnidadesPorCatalogo, int maxPrestamosConcurrentes)
    {
        Modificar(solicitante, tipo,
            tipoAModificar => tipoAModificar.ActualizarTopes(maxUnidadesPorCatalogo, maxPrestamosConcurrentes));
    }

    private void Modificar(Usuario solicitante, TipoUsuario tipo, Action<TipoUsuario> cambio)
    {
        ValidarPuedeModificarTipos(solicitante);
        cambio(tipo);
        repositorio.Actualizar(tipo);
    }

    private void ValidarPuedeModificarTipos(Usuario solicitante)
    {
        if (!solicitante.TienePermiso(Permiso.ModificarTiposUsuario))
        {
            throw new UsuarioNoAutorizadoExcepcion("El usuario no tiene permiso para modificar tipos de usuario");
        }
    }
}
