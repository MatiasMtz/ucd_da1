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
        return null;
    }

    public IReadOnlyList<Usuario> ObtenerTodos()
    {
        return new List<Usuario>();
    }
}
