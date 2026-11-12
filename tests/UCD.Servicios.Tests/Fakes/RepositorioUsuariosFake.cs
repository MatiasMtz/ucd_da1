using UCD.Dominio.Usuarios;
using UCD.Dominio.Usuarios.Tipos;

namespace UCD.Servicios.Tests.Fakes;

internal class RepositorioUsuariosFake : IRepositorioUsuarios
{
    private readonly List<Usuario> usuarios = [];

    public List<Usuario> Actualizados { get; } = [];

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
        Actualizados.Add(usuario);
    }

    public int ContarActivosDelTipo(TipoUsuario tipo)
    {
        return usuarios.Count(usuario => usuario.Activo && usuario.Tipo == tipo);
    }
}
