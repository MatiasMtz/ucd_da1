using UCD.Dominio.Usuarios.Tipos;

namespace UCD.Persistencia.Usuarios;

public class RepositorioTiposUsuarioBaseDeDatos : IRepositorioTiposUsuario
{
    private readonly ContextoUCD contexto;

    public RepositorioTiposUsuarioBaseDeDatos(ContextoUCD contexto)
    {
        this.contexto = contexto;
    }

    public IReadOnlyList<TipoUsuario> ObtenerTodos()
    {
        return new List<TipoUsuario>();
    }

    public void Actualizar(TipoUsuario tipo)
    {
    }
}
