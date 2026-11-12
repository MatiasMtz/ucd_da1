using Microsoft.EntityFrameworkCore;
using UCD.Dominio.Usuarios;
using UCD.Dominio.Usuarios.Tipos;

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
        return contexto.Usuarios.Any(usuario => usuario.Email.ToLower() == email.ToLower());
    }

    public bool ExisteDni(string dni)
    {
        return contexto.Usuarios.Any(usuario => usuario.Dni == dni);
    }

    public Usuario? ObtenerPorEmail(string email)
    {
        return contexto.Usuarios
            .Include(usuario => usuario.Tipo)
            .FirstOrDefault(usuario => usuario.Email.ToLower() == email.ToLower());
    }

    public IReadOnlyList<Usuario> ObtenerTodos()
    {
        return contexto.Usuarios
            .Include(usuario => usuario.Tipo)
            .ToList();
    }

    public void Actualizar(Usuario usuario)
    {
        contexto.SaveChanges();
    }

    public int ContarActivosDelTipo(TipoUsuario tipo)
    {
        return contexto.Usuarios.Count(usuario => usuario.Activo && usuario.Tipo.Id == tipo.Id);
    }
}
