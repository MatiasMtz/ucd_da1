using UCD.Dominio.Usuarios;

namespace UCD.Servicios.Usuarios;

public interface IServicioAutenticacion
{
    Usuario IniciarSesion(string email, string contrasena);

    void CambiarContrasena(Usuario usuario, string contrasenaActual, string nuevaContrasena);
}
