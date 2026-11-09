using UCD.Dominio.Usuarios;
using UCD.Dominio.Usuarios.Tipos;

namespace UCD.Servicios.Usuarios;

public interface IServicioUsuarios
{
    void ActualizarNombre(Usuario solicitante, Usuario usuario, string nombre);

    void ActualizarApellido(Usuario solicitante, Usuario usuario, string apellido);

    void ActualizarEmail(Usuario solicitante, Usuario usuario, string email);

    void CambiarTipo(Usuario solicitante, Usuario usuario, TipoUsuario tipo);

    IReadOnlyList<Usuario> ListarUsuarios(Usuario solicitante);

    void Desactivar(Usuario solicitante, Usuario usuario);

    void Reactivar(Usuario solicitante, Usuario usuario);

    Usuario DarDeAlta(
        Usuario solicitante,
        string dni,
        string nombre,
        string apellido,
        string email,
        string contraseña,
        TipoUsuario tipo);
}
