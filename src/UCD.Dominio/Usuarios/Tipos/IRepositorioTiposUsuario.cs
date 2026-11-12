namespace UCD.Dominio.Usuarios.Tipos;

public interface IRepositorioTiposUsuario
{
    IReadOnlyList<TipoUsuario> ObtenerTodos();

    void Actualizar(TipoUsuario tipo);

    TipoUsuario ObtenerSinPermisos();

    Administrador? ObtenerAdministrador();
}
