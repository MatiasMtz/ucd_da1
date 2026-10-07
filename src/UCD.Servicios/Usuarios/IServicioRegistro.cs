using UCD.Dominio.Usuarios;

namespace UCD.Servicios.Usuarios;

public interface IServicioRegistro
{
    Usuario Registrar(
        string dni,
        string nombre,
        string apellido,
        string email,
        string contraseña);
}