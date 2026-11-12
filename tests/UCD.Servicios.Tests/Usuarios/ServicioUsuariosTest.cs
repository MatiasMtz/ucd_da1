using UCD.Dominio.Auditoria;
using UCD.Dominio.Usuarios;
using UCD.Dominio.Usuarios.Tipos;
using UCD.Servicios.Auditoria;
using UCD.Servicios.Excepciones;
using UCD.Servicios.Tests.Fakes;
using UCD.Servicios.Usuarios;

namespace UCD.Servicios.Tests.Usuarios;

[TestClass]
public class ServicioUsuariosTest
{
    private const string DniValido = "12345672";
    private const string NombreValido = "Juan";
    private const string ApellidoValido = "Pérez";
    private const string EmailValido = "juan@ucd.edu.uy";
    private const string ContraseñaValida = "Clave1234";
    private const string NombreNuevo = "Martina";
    private const string ApellidoNuevo = "González";
    private const string EmailNuevo = "martina@ucd.edu.uy";
    private const string DniOtroUsuario = "45678905";
    private const string EmailOtroUsuario = "ana@ucd.edu.uy";

    private readonly DateTime ahora = new(2026, 11, 11, 10, 30, 0);

    private RepositorioUsuariosFake repositorioUsuarios = null!;
    private RepositorioAuditoriaFake repositorioAuditoria = null!;
    private ServicioAuditoria servicioAuditoria = null!;
    private ServicioUsuarios servicioUsuarios = null!;

    [TestInitialize]
    public void Inicializar()
    {
        repositorioUsuarios = new RepositorioUsuariosFake();
        repositorioAuditoria = new RepositorioAuditoriaFake();
        servicioAuditoria = new ServicioAuditoria(repositorioAuditoria, new RelojFake(ahora));
        servicioUsuarios = new ServicioUsuarios(repositorioUsuarios, servicioAuditoria);
    }

    private Usuario CrearUsuarioValido()
    {
        return new Usuario(DniValido, NombreValido, ApellidoValido, EmailValido, ContraseñaValida);
    }

    private Usuario CrearOtroUsuario()
    {
        return new Usuario(DniOtroUsuario, NombreValido, ApellidoValido, EmailOtroUsuario, ContraseñaValida);
    }

    private Usuario CrearAdministrador()
    {
        var administrador = CrearUsuarioValido();
        administrador.CambiarTipo(new Administrador());
        return administrador;
    }

    private Usuario CrearUnicoAdministradorGuardado()
    {
        var unicoAdministrador = CrearOtroUsuario();
        unicoAdministrador.CambiarTipo(new Administrador());
        repositorioUsuarios.Agregar(unicoAdministrador);
        return unicoAdministrador;
    }

    private Usuario GuardarConTipo(Usuario usuario, TipoUsuario tipo)
    {
        usuario.CambiarTipo(tipo);
        repositorioUsuarios.Agregar(usuario);
        return usuario;
    }

    [TestMethod]
    public void Constructor_RepositorioNulo_LanzaRepositorioNuloExcepcion()
    {
        IRepositorioUsuarios repositorioNulo = null!;

        Assert.ThrowsExactly<RepositorioNuloExcepcion>(() => new ServicioUsuarios(repositorioNulo, servicioAuditoria));
    }

    [TestMethod]
    public void Constructor_ServicioAuditoriaNulo_LanzaServicioNuloExcepcion()
    {
        IServicioAuditoria servicioAuditoriaNulo = null!;

        Assert.ThrowsExactly<ServicioNuloExcepcion>(
            () => new ServicioUsuarios(repositorioUsuarios, servicioAuditoriaNulo));
    }

    [TestMethod]
    public void ActualizarNombre_UsuarioModificaSusPropiosDatos_ActualizaNombre()
    {
        var usuario = CrearUsuarioValido();

        servicioUsuarios.ActualizarNombre(usuario, usuario, NombreNuevo);

        Assert.AreEqual(NombreNuevo, usuario.Nombre);
    }

    [TestMethod]
    public void ActualizarNombre_UsuarioModificaSusPropiosDatos_GuardaElCambioEnElRepositorio()
    {
        var usuario = CrearUsuarioValido();

        servicioUsuarios.ActualizarNombre(usuario, usuario, NombreNuevo);

        Assert.Contains(usuario, repositorioUsuarios.Actualizados);
    }

    [TestMethod]
    public void ActualizarNombre_AdministradorModificaAOtroUsuario_ActualizaNombre()
    {
        var administrador = CrearAdministrador();
        var otroUsuario = CrearOtroUsuario();

        servicioUsuarios.ActualizarNombre(administrador, otroUsuario, NombreNuevo);

        Assert.AreEqual(NombreNuevo, otroUsuario.Nombre);
    }

    [TestMethod]
    public void ActualizarNombre_UsuarioSinPermisoModificaAOtro_LanzaUsuarioNoAutorizadoExcepcion()
    {
        var solicitante = CrearUsuarioValido();
        var otroUsuario = CrearOtroUsuario();

        Assert.ThrowsExactly<UsuarioNoAutorizadoExcepcion>(
            () => servicioUsuarios.ActualizarNombre(solicitante, otroUsuario, NombreNuevo));
    }

    [TestMethod]
    public void ActualizarApellido_UsuarioModificaSusPropiosDatos_ActualizaApellido()
    {
        var usuario = CrearUsuarioValido();

        servicioUsuarios.ActualizarApellido(usuario, usuario, ApellidoNuevo);

        Assert.AreEqual(ApellidoNuevo, usuario.Apellido);
    }

    [TestMethod]
    public void ActualizarApellido_UsuarioModificaSusPropiosDatos_GuardaElCambioEnElRepositorio()
    {
        var usuario = CrearUsuarioValido();

        servicioUsuarios.ActualizarApellido(usuario, usuario, ApellidoNuevo);

        Assert.Contains(usuario, repositorioUsuarios.Actualizados);
    }

    [TestMethod]
    public void ActualizarEmail_UsuarioModificaSusPropiosDatos_ActualizaEmail()
    {
        var usuario = CrearUsuarioValido();

        servicioUsuarios.ActualizarEmail(usuario, usuario, EmailNuevo);

        Assert.AreEqual(EmailNuevo, usuario.Email);
    }

    [TestMethod]
    public void ActualizarEmail_UsuarioModificaSusPropiosDatos_GuardaElCambioEnElRepositorio()
    {
        var usuario = CrearUsuarioValido();

        servicioUsuarios.ActualizarEmail(usuario, usuario, EmailNuevo);

        Assert.Contains(usuario, repositorioUsuarios.Actualizados);
    }

    [TestMethod]
    public void ActualizarEmail_CorreoDeOtroUsuario_LanzaEmailDuplicadoExcepcion()
    {
        var usuario = CrearUsuarioValido();
        repositorioUsuarios.Agregar(usuario);
        repositorioUsuarios.Agregar(CrearOtroUsuario());

        Assert.ThrowsExactly<EmailDuplicadoExcepcion>(
            () => servicioUsuarios.ActualizarEmail(usuario, usuario, EmailOtroUsuario));
    }

    [TestMethod]
    public void ActualizarEmail_MismoCorreoQueYaTiene_ConservaEmail()
    {
        var usuario = CrearUsuarioValido();
        repositorioUsuarios.Agregar(usuario);

        servicioUsuarios.ActualizarEmail(usuario, usuario, EmailValido);

        Assert.AreEqual(EmailValido, usuario.Email);
    }

    [TestMethod]
    public void CambiarTipo_AdministradorCambiaElTipoDeOtro_CambiaTipo()
    {
        var administrador = CrearAdministrador();
        var otroUsuario = CrearOtroUsuario();

        servicioUsuarios.CambiarTipo(administrador, otroUsuario, new Docente());

        Assert.IsInstanceOfType<Docente>(otroUsuario.Tipo);
    }

    [TestMethod]
    public void CambiarTipo_AdministradorCambiaElTipoDeOtro_GuardaElCambioEnElRepositorio()
    {
        var administrador = CrearAdministrador();
        var otroUsuario = CrearOtroUsuario();

        servicioUsuarios.CambiarTipo(administrador, otroUsuario, new Docente());

        Assert.Contains(otroUsuario, repositorioUsuarios.Actualizados);
    }

    [TestMethod]
    public void CambiarTipo_AdministradorCambiaElTipoDeOtro_RegistraElCambioDeTipoEnElLog()
    {
        var administrador = CrearAdministrador();
        var otroUsuario = CrearOtroUsuario();

        servicioUsuarios.CambiarTipo(administrador, otroUsuario, new Docente());

        Assert.AreEqual(AccionesAuditoria.CambioTipoUsuario, repositorioAuditoria.Registros.Single().Accion);
    }

    [TestMethod]
    public void CambiarTipo_AdministradorCambiaElTipoDeOtro_RegistraAlAdministradorComoEjecutor()
    {
        var administrador = CrearAdministrador();
        var otroUsuario = CrearOtroUsuario();

        servicioUsuarios.CambiarTipo(administrador, otroUsuario, new Docente());

        Assert.AreSame(administrador, repositorioAuditoria.Registros.Single().Ejecutor);
    }

    [TestMethod]
    public void CambiarTipo_AdministradorCambiaSuPropioTipo_LanzaOperacionNoPermitidaExcepcion()
    {
        var administrador = CrearAdministrador();

        Assert.ThrowsExactly<OperacionNoPermitidaExcepcion>(
            () => servicioUsuarios.CambiarTipo(administrador, administrador, new Docente()));
    }

    [TestMethod]
    public void CambiarTipo_AdministradorCambiaSuPropioTipo_NoRegistraNadaEnElLog()
    {
        var administrador = CrearAdministrador();

        Assert.ThrowsExactly<OperacionNoPermitidaExcepcion>(
            () => servicioUsuarios.CambiarTipo(administrador, administrador, new Docente()));

        Assert.IsEmpty(repositorioAuditoria.Registros);
    }

    [TestMethod]
    public void CambiarTipo_HayOtroAdministradorActivo_CambiaElTipo()
    {
        var tipoAdministrador = new Administrador();
        var solicitante = GuardarConTipo(CrearUsuarioValido(), tipoAdministrador);
        var otroAdministrador = GuardarConTipo(CrearOtroUsuario(), tipoAdministrador);

        servicioUsuarios.CambiarTipo(solicitante, otroAdministrador, new Docente());

        Assert.IsInstanceOfType<Docente>(otroAdministrador.Tipo);
    }

    [TestMethod]
    public void CambiarTipo_UnicoAdministradorActivoPasaADocente_LanzaUltimoAdministradorExcepcion()
    {
        var solicitante = CrearAdministrador();
        var unicoAdministrador = CrearUnicoAdministradorGuardado();

        Assert.ThrowsExactly<UltimoAdministradorExcepcion>(
            () => servicioUsuarios.CambiarTipo(solicitante, unicoAdministrador, new Docente()));
    }

    [TestMethod]
    public void CambiarTipo_UnicoAdministradorActivoPasaADocente_ConservaSuTipo()
    {
        var solicitante = CrearAdministrador();
        var unicoAdministrador = CrearUnicoAdministradorGuardado();

        Assert.ThrowsExactly<UltimoAdministradorExcepcion>(
            () => servicioUsuarios.CambiarTipo(solicitante, unicoAdministrador, new Docente()));

        Assert.IsInstanceOfType<Administrador>(unicoAdministrador.Tipo);
    }

    [TestMethod]
    public void CambiarTipo_UsuarioSinPermiso_LanzaUsuarioNoAutorizadoExcepcion()
    {
        var solicitante = CrearUsuarioValido();
        solicitante.CambiarTipo(new Estudiante());
        var otroUsuario = CrearOtroUsuario();

        Assert.ThrowsExactly<UsuarioNoAutorizadoExcepcion>(
            () => servicioUsuarios.CambiarTipo(solicitante, otroUsuario, new Docente()));
    }

    [TestMethod]
    public void CambiarTipo_AdministradorDesactivado_LanzaUsuarioNoAutorizadoExcepcion()
    {
        var administrador = CrearAdministrador();
        administrador.Desactivar();
        var otroUsuario = CrearOtroUsuario();

        Assert.ThrowsExactly<UsuarioNoAutorizadoExcepcion>(
            () => servicioUsuarios.CambiarTipo(administrador, otroUsuario, new Docente()));
    }

    [TestMethod]
    public void Desactivar_AdministradorDesactivaAOtro_UsuarioQuedaInactivo()
    {
        var administrador = CrearAdministrador();
        var otroUsuario = CrearOtroUsuario();

        servicioUsuarios.Desactivar(administrador, otroUsuario);

        Assert.IsFalse(otroUsuario.Activo);
    }

    [TestMethod]
    public void Desactivar_AdministradorDesactivaAOtro_GuardaElCambioEnElRepositorio()
    {
        var administrador = CrearAdministrador();
        var otroUsuario = CrearOtroUsuario();

        servicioUsuarios.Desactivar(administrador, otroUsuario);

        Assert.Contains(otroUsuario, repositorioUsuarios.Actualizados);
    }

    [TestMethod]
    public void Desactivar_AdministradorDesactivaAOtro_RegistraLaDesactivacionEnElLog()
    {
        var administrador = CrearAdministrador();
        var otroUsuario = CrearOtroUsuario();

        servicioUsuarios.Desactivar(administrador, otroUsuario);

        Assert.AreEqual(AccionesAuditoria.DesactivacionUsuario, repositorioAuditoria.Registros.Single().Accion);
    }

    [TestMethod]
    public void Desactivar_AdministradorDesactivaAOtro_RegistraAlAdministradorComoEjecutor()
    {
        var administrador = CrearAdministrador();
        var otroUsuario = CrearOtroUsuario();

        servicioUsuarios.Desactivar(administrador, otroUsuario);

        Assert.AreSame(administrador, repositorioAuditoria.Registros.Single().Ejecutor);
    }

    [TestMethod]
    public void Desactivar_AdministradorSeDesactivaASiMismo_LanzaOperacionNoPermitidaExcepcion()
    {
        var administrador = CrearAdministrador();

        Assert.ThrowsExactly<OperacionNoPermitidaExcepcion>(
            () => servicioUsuarios.Desactivar(administrador, administrador));
    }

    [TestMethod]
    public void Desactivar_HayOtroAdministradorActivo_DesactivaAlUsuario()
    {
        var tipoAdministrador = new Administrador();
        var solicitante = GuardarConTipo(CrearUsuarioValido(), tipoAdministrador);
        var otroAdministrador = GuardarConTipo(CrearOtroUsuario(), tipoAdministrador);

        servicioUsuarios.Desactivar(solicitante, otroAdministrador);

        Assert.IsFalse(otroAdministrador.Activo);
    }

    [TestMethod]
    public void Desactivar_UnicoAdministradorActivo_LanzaUltimoAdministradorExcepcion()
    {
        var solicitante = CrearAdministrador();
        var unicoAdministrador = CrearUnicoAdministradorGuardado();

        Assert.ThrowsExactly<UltimoAdministradorExcepcion>(
            () => servicioUsuarios.Desactivar(solicitante, unicoAdministrador));
    }

    [TestMethod]
    public void Desactivar_UnicoAdministradorActivo_ElUsuarioSigueActivo()
    {
        var solicitante = CrearAdministrador();
        var unicoAdministrador = CrearUnicoAdministradorGuardado();

        Assert.ThrowsExactly<UltimoAdministradorExcepcion>(
            () => servicioUsuarios.Desactivar(solicitante, unicoAdministrador));

        Assert.IsTrue(unicoAdministrador.Activo);
    }

    [TestMethod]
    public void Desactivar_UsuarioSinPermiso_LanzaUsuarioNoAutorizadoExcepcion()
    {
        var solicitante = CrearUsuarioValido();
        solicitante.CambiarTipo(new Estudiante());
        var otroUsuario = CrearOtroUsuario();

        Assert.ThrowsExactly<UsuarioNoAutorizadoExcepcion>(
            () => servicioUsuarios.Desactivar(solicitante, otroUsuario));
    }

    [TestMethod]
    public void Reactivar_AdministradorReactivaAOtro_UsuarioQuedaActivo()
    {
        var administrador = CrearAdministrador();
        var otroUsuario = CrearOtroUsuario();
        otroUsuario.Desactivar();

        servicioUsuarios.Reactivar(administrador, otroUsuario);

        Assert.IsTrue(otroUsuario.Activo);
    }

    [TestMethod]
    public void Reactivar_AdministradorReactivaAOtro_GuardaElCambioEnElRepositorio()
    {
        var administrador = CrearAdministrador();
        var otroUsuario = CrearOtroUsuario();
        otroUsuario.Desactivar();

        servicioUsuarios.Reactivar(administrador, otroUsuario);

        Assert.Contains(otroUsuario, repositorioUsuarios.Actualizados);
    }

    [TestMethod]
    public void Reactivar_UsuarioSinPermiso_LanzaUsuarioNoAutorizadoExcepcion()
    {
        var solicitante = CrearUsuarioValido();
        solicitante.CambiarTipo(new Estudiante());
        var otroUsuario = CrearOtroUsuario();
        otroUsuario.Desactivar();

        Assert.ThrowsExactly<UsuarioNoAutorizadoExcepcion>(
            () => servicioUsuarios.Reactivar(solicitante, otroUsuario));
    }

    [TestMethod]
    public void ActualizarNombre_SolicitanteNulo_LanzaUsuarioNuloExcepcion()
    {
        Usuario solicitanteNulo = null!;
        var usuario = CrearUsuarioValido();

        Assert.ThrowsExactly<UsuarioNuloExcepcion>(
            () => servicioUsuarios.ActualizarNombre(solicitanteNulo, usuario, NombreNuevo));
    }

    [TestMethod]
    public void ListarUsuarios_Administrador_DevuelveTodosLosUsuarios()
    {
        var administrador = CrearAdministrador();
        repositorioUsuarios.Agregar(administrador);
        repositorioUsuarios.Agregar(CrearOtroUsuario());

        IReadOnlyList<Usuario> usuarios = servicioUsuarios.ListarUsuarios(administrador);

        Assert.HasCount(2, usuarios);
    }

    [TestMethod]
    public void ListarUsuarios_UsuarioSinPermiso_LanzaUsuarioNoAutorizadoExcepcion()
    {
        var solicitante = CrearUsuarioValido();
        solicitante.CambiarTipo(new Estudiante());

        Assert.ThrowsExactly<UsuarioNoAutorizadoExcepcion>(() => servicioUsuarios.ListarUsuarios(solicitante));
    }

    [TestMethod]
    public void DarDeAlta_SolicitanteSinPermiso_LanzaUsuarioNoAutorizadoExcepcion()
    {
        var solicitante = CrearUsuarioValido();

        Assert.ThrowsExactly<UsuarioNoAutorizadoExcepcion>(() => servicioUsuarios.DarDeAlta(
            solicitante, DniOtroUsuario, NombreNuevo, ApellidoNuevo, EmailOtroUsuario, ContraseñaValida, new Docente()));
    }

    [TestMethod]
    public void DarDeAlta_SolicitanteNulo_LanzaUsuarioNuloExcepcion()
    {
        Usuario solicitanteNulo = null!;

        Assert.ThrowsExactly<UsuarioNuloExcepcion>(() => servicioUsuarios.DarDeAlta(
            solicitanteNulo, DniOtroUsuario, NombreNuevo, ApellidoNuevo, EmailOtroUsuario, ContraseñaValida, new Docente()));
    }

    [TestMethod]
    public void DarDeAlta_DatosValidos_GuardaElUsuarioEnElRepositorio()
    {
        var administrador = CrearAdministrador();

        var usuario = servicioUsuarios.DarDeAlta(
            administrador, DniOtroUsuario, NombreNuevo, ApellidoNuevo, EmailOtroUsuario, ContraseñaValida, new Docente());

        Assert.Contains(usuario, repositorioUsuarios.ObtenerTodos());
    }

    [TestMethod]
    public void DarDeAlta_DatosValidos_AsignaElTipoElegido()
    {
        var administrador = CrearAdministrador();
        var docente = new Docente();

        var usuario = servicioUsuarios.DarDeAlta(
            administrador, DniOtroUsuario, NombreNuevo, ApellidoNuevo, EmailOtroUsuario, ContraseñaValida, docente);

        Assert.AreEqual(docente, usuario.Tipo);
    }

    [TestMethod]
    public void DarDeAlta_DatosValidos_RegistraElAltaEnElLog()
    {
        var administrador = CrearAdministrador();

        servicioUsuarios.DarDeAlta(
            administrador, DniOtroUsuario, NombreNuevo, ApellidoNuevo, EmailOtroUsuario, ContraseñaValida, new Docente());

        Assert.AreEqual(AccionesAuditoria.AltaUsuario, repositorioAuditoria.Registros.Single().Accion);
    }

    [TestMethod]
    public void DarDeAlta_DatosValidos_RegistraAlAdministradorComoEjecutor()
    {
        var administrador = CrearAdministrador();

        servicioUsuarios.DarDeAlta(
            administrador, DniOtroUsuario, NombreNuevo, ApellidoNuevo, EmailOtroUsuario, ContraseñaValida, new Docente());

        Assert.AreSame(administrador, repositorioAuditoria.Registros.Single().Ejecutor);
    }

    [TestMethod]
    public void DarDeAlta_DatosValidos_ExigeCambioDeContraseñaEnElPrimerIngreso()
    {
        var administrador = CrearAdministrador();

        var usuario = servicioUsuarios.DarDeAlta(
            administrador, DniOtroUsuario, NombreNuevo, ApellidoNuevo, EmailOtroUsuario, ContraseñaValida, new Docente());

        Assert.IsTrue(usuario.DebeCambiarContraseña);
    }

    [TestMethod]
    public void DarDeAlta_DniYaRegistrado_LanzaDniDuplicadoExcepcion()
    {
        var administrador = CrearAdministrador();
        repositorioUsuarios.Agregar(CrearOtroUsuario());

        Assert.ThrowsExactly<DniDuplicadoExcepcion>(() => servicioUsuarios.DarDeAlta(
            administrador, DniOtroUsuario, NombreNuevo, ApellidoNuevo, EmailNuevo, ContraseñaValida, new Docente()));
    }

    [TestMethod]
    public void DarDeAlta_EmailYaRegistrado_LanzaEmailDuplicadoExcepcion()
    {
        var administrador = CrearAdministrador();
        repositorioUsuarios.Agregar(CrearUsuarioValido());

        Assert.ThrowsExactly<EmailDuplicadoExcepcion>(() => servicioUsuarios.DarDeAlta(
            administrador, DniOtroUsuario, NombreNuevo, ApellidoNuevo, EmailValido, ContraseñaValida, new Docente()));
    }
}
