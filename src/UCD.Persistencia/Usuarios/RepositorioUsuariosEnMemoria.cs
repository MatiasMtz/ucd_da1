using UCD.Dominio.Usuarios;
using UCD.Dominio.Usuarios.Tipos;

namespace UCD.Persistencia.Usuarios;

public class RepositorioUsuariosEnMemoria : IRepositorioUsuarios
{
    private readonly List<Usuario> usuarios = [];

    public void Agregar(Usuario usuario)
    {
        usuarios.Add(usuario);
    }

    public bool ExisteEmail(string email)
    {
        return usuarios.Any(usuario => string.Equals(usuario.Email, email, StringComparison.OrdinalIgnoreCase));
    }

    public bool ExisteDni(string dni)
    {
        return usuarios.Any(usuario => usuario.Dni == dni);
    }

    public Usuario? ObtenerPorEmail(string email)
    {
        return usuarios.FirstOrDefault(usuario => string.Equals(usuario.Email, email, StringComparison.OrdinalIgnoreCase));
    }

    public IReadOnlyList<Usuario> ObtenerTodos()
    {
        return usuarios;
    }

    public void Actualizar(Usuario usuario)
    {
    }

    public int ContarActivosDelTipo(TipoUsuario tipo)
    {
        return usuarios.Count(usuario => usuario.Activo && usuario.Tipo == tipo);
    }
}
