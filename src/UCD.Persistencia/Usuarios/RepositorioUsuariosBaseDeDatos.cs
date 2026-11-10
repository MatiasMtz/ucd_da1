using Microsoft.EntityFrameworkCore;
using UCD.Dominio.Usuarios;

namespace UCD.Persistencia.Usuarios;

public class RepositorioUsuariosBaseDeDatos : IRepositorioUsuarios
{
    private readonly ContextoUCD contexto;

    public RepositorioUsuariosBaseDeDatos(ContextoUCD contexto)
    {
        this.contexto = contexto;
    }

    public void Agregar(Usuario usuario)
    {
        contexto.Usuarios.Add(usuario);
        contexto.SaveChanges();
    }

    public bool ExisteEmail(string email)
    {
        return false;
    }

    public bool ExisteDni(string dni)
    {
        return false;
    }

    public Usuario? ObtenerPorEmail(string email)
    {
        return contexto.Usuarios
            .Include(usuario => usuario.Tipo)
            .FirstOrDefault(usuario => usuario.Email == email);
    }

    public IReadOnlyList<Usuario> ObtenerTodos()
    {
        return new List<Usuario>();
    }
}
