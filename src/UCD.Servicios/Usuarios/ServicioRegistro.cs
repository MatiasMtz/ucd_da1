using UCD.Dominio.Auditoria;
using UCD.Dominio.Usuarios;
using UCD.Dominio.Usuarios.Tipos;
using UCD.Servicios.Auditoria;
using UCD.Servicios.Excepciones;

namespace UCD.Servicios.Usuarios;

public class ServicioRegistro : IServicioRegistro
{
    private readonly IRepositorioUsuarios repositorio;
    private readonly IRepositorioTiposUsuario repositorioTipos;
    private readonly IServicioAuditoria servicioAuditoria;

    public ServicioRegistro(IRepositorioUsuarios repositorio, IRepositorioTiposUsuario repositorioTipos,
        IServicioAuditoria servicioAuditoria)
    {
        ValidarRepositorioNoNulo(repositorio);
        ValidarRepositorioDeTiposNoNulo(repositorioTipos);
        ValidarServicioAuditoriaNoNulo(servicioAuditoria);

        this.repositorio = repositorio;
        this.repositorioTipos = repositorioTipos;
        this.servicioAuditoria = servicioAuditoria;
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

        usuario.CambiarTipo(repositorioTipos.ObtenerSinPermisos());
        repositorio.Agregar(usuario);
        servicioAuditoria.Registrar(usuario, AccionesAuditoria.Autorregistro);

        return usuario;
    }

    private void ValidarRepositorioNoNulo(IRepositorioUsuarios repositorio)
    {
        if (repositorio is null)
        {
            throw new RepositorioNuloExcepcion("El repositorio es obligatorio");
        }
    }

    private void ValidarRepositorioDeTiposNoNulo(IRepositorioTiposUsuario repositorioTipos)
    {
        if (repositorioTipos is null)
        {
            throw new RepositorioNuloExcepcion("El repositorio de tipos de usuario es obligatorio");
        }
    }

    private void ValidarServicioAuditoriaNoNulo(IServicioAuditoria servicioAuditoria)
    {
        if (servicioAuditoria is null)
        {
            throw new ServicioNuloExcepcion("El servicio de auditoría es obligatorio");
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