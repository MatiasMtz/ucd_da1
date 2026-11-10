namespace UCD.Dominio.Usuarios;

public interface IRepositorioUsuarios
{
    void Agregar(Usuario usuario);
    bool ExisteEmail(string email);
    bool ExisteDni(string dni);
    Usuario? ObtenerPorEmail(string email);
    IReadOnlyList<Usuario> ObtenerTodos();
    void Actualizar(Usuario usuario);
}
