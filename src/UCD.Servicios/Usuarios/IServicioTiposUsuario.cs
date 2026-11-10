using UCD.Dominio.Usuarios;
using UCD.Dominio.Usuarios.Tipos;

namespace UCD.Servicios.Usuarios;

public interface IServicioTiposUsuario
{
    IReadOnlyList<TipoUsuario> ObtenerTipos(Usuario solicitante);

    void ActualizarDescripcion(Usuario solicitante, TipoUsuario tipo, string descripcion);

    void ActualizarImagen(Usuario solicitante, TipoUsuario tipo, string imagen);

    void ActualizarTopes(Usuario solicitante, TipoUsuario tipo, int maxUnidadesPorCatalogo, int maxPrestamosConcurrentes);
}
