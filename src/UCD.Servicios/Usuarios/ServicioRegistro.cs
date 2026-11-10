using UCD.Dominio.Usuarios;
using UCD.Dominio.Usuarios.Tipos;
using UCD.Servicios.Excepciones;

namespace UCD.Servicios.Usuarios;

public class ServicioRegistro : IServicioRegistro
{
    private readonly IRepositorioUsuarios repositorio;

    public ServicioRegistro(IRepositorioUsuarios repositorio, IRepositorioTiposUsuario repositorioTipos)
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

        ValidarDniNoRegistrado(dni);
        ValidarEmailNoRegistrado(email);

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

    private void ValidarDniNoRegistrado(string dni)
    {
        if (repositorio.ExisteDni(dni))
        {
            throw new DniDuplicadoExcepcion("Ya existe un usuario con ese DNI");
        }
    }

    private void ValidarEmailNoRegistrado(string email)
    {
        if (repositorio.ExisteEmail(email))
        {
            throw new EmailDuplicadoExcepcion("Ya existe un usuario con ese correo");
        }
    }
}