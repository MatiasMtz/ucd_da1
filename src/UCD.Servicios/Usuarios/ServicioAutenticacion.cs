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

    public Usuario IniciarSesion(string email, string contraseña)
    {
        var usuario = repositorio.ObtenerPorEmail(email);
        ValidarCredenciales(usuario, contraseña);
        return usuario!;
    }

    public void CambiarContraseña(Usuario usuario, string contraseñaActual, string nuevaContraseña)
    {
        usuario.CambiarContraseña(contraseñaActual, nuevaContraseña);
    }

    private void ValidarRepositorioNoNulo(IRepositorioUsuarios repositorio)
    {
        if (repositorio is null)
        {
            throw new RepositorioNuloExcepcion("El repositorio es obligatorio");
        }
    }

    private void ValidarCredenciales(Usuario? usuario, string contraseña)
    {
        if (usuario is null || !usuario.Activo || !usuario.ContraseñaEsCorrecta(contraseña))
        {
            throw new CredencialesInvalidasExcepcion("El correo o la contraseña no son correctos");
        }
    }
}
