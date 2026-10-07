using UCD.Dominio.Usuarios;
using UCD.Servicios.Excepciones;

namespace UCD.Servicios.Usuarios;

public class ServicioRegistro : IServicioRegistro
{
    private readonly IRepositorioUsuarios repositorio;

    public ServicioRegistro(IRepositorioUsuarios repositorio)
    {
        ValidarRepositorioNoNulo(repositorio);

        this.repositorio = repositorio;
    }

    public Usuario Registrar(
        string dni,
        string nombre,
        string apellido,
        string email,
        string contraseña)
    {
        var usuario = new Usuario(dni, nombre, apellido, email, contraseña);

        repositorio.Agregar(usuario);

        return usuario;
    }

    private void ValidarRepositorioNoNulo(IRepositorioUsuarios repositorio)
    {
        if (repositorio is null)
        {
            throw new RepositorioNuloExcepcion("El repositorio es obligatorio");
        }
    }
}
