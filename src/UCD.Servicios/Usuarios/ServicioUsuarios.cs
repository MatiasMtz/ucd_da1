using UCD.Dominio.Auditoria;
using UCD.Dominio.Usuarios;
using UCD.Dominio.Usuarios.Tipos;
using UCD.Servicios.Auditoria;
using UCD.Servicios.Excepciones;

namespace UCD.Servicios.Usuarios;

public class ServicioUsuarios : IServicioUsuarios
{
    private const int UnicoAdministradorActivo = 1;

    private readonly IRepositorioUsuarios repositorio;
    private readonly IServicioAuditoria servicioAuditoria;

    public ServicioUsuarios(IRepositorioUsuarios repositorio, IServicioAuditoria servicioAuditoria)
    {
        ValidarRepositorioNoNulo(repositorio);
        ValidarServicioAuditoriaNoNulo(servicioAuditoria);

        this.repositorio = repositorio;
        this.servicioAuditoria = servicioAuditoria;
    }

    public void ActualizarNombre(Usuario solicitante, Usuario usuario, string nombre)
    {
        ValidarPuedeModificar(solicitante, usuario);
        usuario.ActualizarNombre(nombre);
        repositorio.Actualizar(usuario);
    }

    public void ActualizarApellido(Usuario solicitante, Usuario usuario, string apellido)
    {
        ValidarPuedeModificar(solicitante, usuario);
        usuario.ActualizarApellido(apellido);
        repositorio.Actualizar(usuario);
    }

    public void ActualizarEmail(Usuario solicitante, Usuario usuario, string email)
    {
        ValidarPuedeModificar(solicitante, usuario);
        ValidarEmailNoUsadoPorOtro(usuario, email);
        usuario.ActualizarEmail(email);
        repositorio.Actualizar(usuario);
    }

    public void CambiarTipo(Usuario solicitante, Usuario usuario, TipoUsuario tipo)
    {
        ValidarGestionaUsuarios(solicitante);
        ValidarNoEsElMismoUsuario(solicitante, usuario);
        ValidarNoEsElUltimoAdministrador(usuario);
        usuario.CambiarTipo(tipo);
        repositorio.Actualizar(usuario);
        servicioAuditoria.Registrar(solicitante, AccionesAuditoria.CambioTipoUsuario);
    }

    public IReadOnlyList<Usuario> ListarUsuarios(Usuario solicitante)
    {
        ValidarGestionaUsuarios(solicitante);
        return repositorio.ObtenerTodos();
    }

    public void Desactivar(Usuario solicitante, Usuario usuario)
    {
        ValidarGestionaUsuarios(solicitante);
        ValidarNoEsElMismoUsuario(solicitante, usuario);
        ValidarNoEsElUltimoAdministrador(usuario);
        usuario.Desactivar();
        repositorio.Actualizar(usuario);
        servicioAuditoria.Registrar(solicitante, AccionesAuditoria.DesactivacionUsuario);
    }

    public void Reactivar(Usuario solicitante, Usuario usuario)
    {
        ValidarGestionaUsuarios(solicitante);
        usuario.Activar();
        repositorio.Actualizar(usuario);
    }

    public Usuario DarDeAlta(
        Usuario solicitante,
        string dni,
        string nombre,
        string apellido,
        string email,
        string contraseña,
        TipoUsuario tipo)
    {
        ValidarGestionaUsuarios(solicitante);
        ValidarDniNoRegistrado(dni);
        ValidarEmailNoRegistrado(email);
        var usuario = new Usuario(dni, nombre, apellido, email, contraseña);
        usuario.CambiarTipo(tipo);
        usuario.ExigirCambioDeContraseña();
        repositorio.Agregar(usuario);
        servicioAuditoria.Registrar(solicitante, AccionesAuditoria.AltaUsuario);
        return usuario;
    }

    private void ValidarPuedeModificar(Usuario solicitante, Usuario usuario)
    {
        ValidarSolicitanteNoNulo(solicitante);
        if (!EsElMismoUsuario(solicitante, usuario) && !solicitante.TienePermiso(Permiso.GestionarUsuarios))
        {
            throw new UsuarioNoAutorizadoExcepcion("El usuario no tiene permiso para modificar a otro usuario");
        }
    }

    private void ValidarEmailNoUsadoPorOtro(Usuario usuario, string email)
    {
        if (usuario.Email != email && repositorio.ExisteEmail(email))
        {
            throw new EmailDuplicadoExcepcion("El correo ya está registrado por otro usuario");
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

    private void ValidarGestionaUsuarios(Usuario solicitante)
    {
        ValidarSolicitanteNoNulo(solicitante);
        if (!solicitante.TienePermiso(Permiso.GestionarUsuarios))
        {
            throw new UsuarioNoAutorizadoExcepcion("El usuario no tiene permiso para gestionar usuarios");
        }
    }

    private void ValidarSolicitanteNoNulo(Usuario solicitante)
    {
        if (solicitante is null)
        {
            throw new UsuarioNuloExcepcion("El usuario que realiza la operación es obligatorio");
        }
    }

    private void ValidarNoEsElMismoUsuario(Usuario solicitante, Usuario usuario)
    {
        if (EsElMismoUsuario(solicitante, usuario))
        {
            throw new OperacionNoPermitidaExcepcion("El usuario no puede realizar esta operación sobre sí mismo");
        }
    }

    private bool EsElMismoUsuario(Usuario solicitante, Usuario usuario)
    {
        return solicitante.Dni == usuario.Dni;
    }

    private void ValidarNoEsElUltimoAdministrador(Usuario usuario)
    {
        if (EsElUltimoAdministrador(usuario))
        {
            throw new UltimoAdministradorExcepcion("No se puede dejar al sistema sin un administrador activo");
        }
    }

    private bool EsElUltimoAdministrador(Usuario usuario)
    {
        return usuario.TienePermiso(Permiso.GestionarUsuarios)
               && repositorio.ContarActivosDelTipo(usuario.Tipo) <= UnicoAdministradorActivo;
    }

    private void ValidarRepositorioNoNulo(IRepositorioUsuarios repositorio)
    {
        if (repositorio is null)
        {
            throw new RepositorioNuloExcepcion("El repositorio es obligatorio");
        }
    }

    private void ValidarServicioAuditoriaNoNulo(IServicioAuditoria servicioAuditoria)
    {
        if (servicioAuditoria is null)
        {
            throw new ServicioNuloExcepcion("El servicio de auditoría es obligatorio");
        }
    }
}
