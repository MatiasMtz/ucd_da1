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
        return contexto.TiposUsuario.ToList();
    }

    public void Actualizar(TipoUsuario tipo)
    {
        contexto.TiposUsuario.Update(tipo);
        contexto.SaveChanges();
    }

    public TipoUsuario ObtenerSinPermisos()
    {
        return contexto.TiposUsuario.OfType<SinPermisos>().First();
    }

    public Administrador? ObtenerAdministrador()
    {
        return contexto.TiposUsuario.OfType<Administrador>().FirstOrDefault();
    }
}
