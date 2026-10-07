using UCD.Dominio.Usuarios;
using UCD.Servicios.Excepciones;

namespace UCD.Servicios.Usuarios;

public class ServicioAutenticacion : IServicioAutenticacion
{
    private readonly IRepositorioUsuarios repositorio;

    public ServicioAutenticacion(IRepositorioUsuarios repositorio)
    {
        this.repositorio = repositorio;
    }

    public Usuario IniciarSesion(string email, string contraseña)
    {
        var usuario = repositorio.ObtenerPorEmail(email)!;
        ValidarContraseña(usuario, contraseña);
        return usuario;
    }

    private void ValidarContraseña(Usuario usuario, string contraseña)
    {
        if (!usuario.ContraseñaEsCorrecta(contraseña))
        {
            throw new CredencialesInvalidasExcepcion("El correo o la contraseña no son correctos");
        }
    }
}
