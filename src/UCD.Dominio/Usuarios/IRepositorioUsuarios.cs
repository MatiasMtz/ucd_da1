namespace UCD.Dominio.Usuarios;

public interface IRepositorioUsuarios
{
    void Agregar(Usuario usuario);
    bool ExisteEmail(string email);
}
