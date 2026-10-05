using UCD.Dominio.Usuarios;

namespace UCD.Servicios.Usuarios;

public interface IServicioUsuarios
{
    void ActualizarNombre(Usuario solicitante, Usuario usuario, string nombre);

    void ActualizarApellido(Usuario solicitante, Usuario usuario, string apellido);

    void ActualizarEmail(Usuario solicitante, Usuario usuario, string email);
}
