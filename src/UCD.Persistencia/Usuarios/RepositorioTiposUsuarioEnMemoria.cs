using UCD.Dominio.Usuarios.Tipos;

namespace UCD.Persistencia.Usuarios;

public class RepositorioTiposUsuarioEnMemoria : IRepositorioTiposUsuario
{
    public IReadOnlyList<TipoUsuario> ObtenerTodos()
    {
        return [];
    }

    public void Actualizar(TipoUsuario tipo)
    {
    }
}
