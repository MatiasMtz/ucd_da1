using UCD.Dominio.Usuarios;

namespace UCD.Servicios.Usuarios;

public interface IServicioAutenticacion
{
    Usuario IniciarSesion(string email, string contraseña);

    void CambiarContraseña(Usuario usuario, string contraseñaActual, string nuevaContraseña);
}
