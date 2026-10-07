using UCD.Dominio.Usuarios;

namespace UCD.Servicios.Tests.Fakes;

internal class RepositorioUsuariosFake : IRepositorioUsuarios
{
    private readonly List<Usuario> usuarios = new();

    public void Agregar(Usuario usuario)
    {
        usuarios.Add(usuario);
    }

    public bool ExisteEmail(string email)
    {
        return usuarios.Any(usuario => usuario.Email == email);
    }
    public bool ExisteDni(string dni)
    {
        return usuarios.Any(usuario => usuario.Dni == dni);
    }
}
