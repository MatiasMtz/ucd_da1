using UCD.Dominio.Usuarios;
using UCD.Dominio.Usuarios.Tipos;

namespace UCD.Servicios.Usuarios;

public interface IServicioTiposUsuario
{
    void ActualizarDescripcion(Usuario solicitante, TipoUsuario tipo, string descripcion);
}
