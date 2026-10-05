using UCD.Dominio.Usuarios;

namespace UCD.Servicios.Usuarios;

public interface IServicioUsuarios
{
    void ActualizarNombre(Usuario solicitante, Usuario usuario, string nombre);
}
