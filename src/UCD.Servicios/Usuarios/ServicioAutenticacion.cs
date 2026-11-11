using UCD.Dominio.Usuarios;
using UCD.Servicios.Excepciones;

namespace UCD.Servicios.Usuarios;

public class ServicioAutenticacion : IServicioAutenticacion
{
    private readonly IRepositorioUsuarios repositorio;

    public ServicioAutenticacion(IRepositorioUsuarios repositorio)
    {
        ValidarRepositorioNoNulo(repositorio);

        this.repositorio = repositorio;
    }

    public Usuario IniciarSesion(string email, string contrasena)
    {
        Usuario? usuario = repositorio.ObtenerPorEmail(email);
        ValidarCredenciales(usuario, contrasena);
        return usuario!;
    }

    public void CambiarContrasena(Usuario usuario, string contrasenaActual, string nuevaContrasena)
    {
        usuario.CambiarContraseña(contrasenaActual, nuevaContrasena);
        repositorio.Actualizar(usuario);
    }

    private void ValidarRepositorioNoNulo(IRepositorioUsuarios repositorio)
    {
        if (repositorio is null)
        {
            throw new RepositorioNuloExcepcion("El repositorio es obligatorio");
        }
    }

    private void ValidarCredenciales(Usuario? usuario, string contrasena)
    {
        if (usuario is null || !usuario.Activo || !usuario.ContraseñaEsCorrecta(contrasena))
        {
            throw new CredencialesInvalidasExcepcion("El correo o la contraseña no son correctos");
        }
    }
}
