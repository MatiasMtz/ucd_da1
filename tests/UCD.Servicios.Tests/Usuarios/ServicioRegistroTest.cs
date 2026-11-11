using UCD.Dominio.Excepciones;
using UCD.Dominio.Usuarios;
using UCD.Dominio.Usuarios.Tipos;
using UCD.Servicios.Excepciones;
using UCD.Servicios.Tests.Fakes;
using UCD.Servicios.Usuarios;

namespace UCD.Servicios.Tests.Usuarios;

[TestClass]
public class ServicioRegistroTest
{
    private const string DniValido = "12345672";
    private const string NombreValido = "Federica";
    private const string ApellidoValido = "Aguilera";
    private const string CorreoValido = "federica@email.com";
    private const string ContraseñaValida = "Password123";
    private const string OtroDniValido = "45678905";
    private const string OtroCorreoValido = "ana@email.com";
    private const string DniInvalido = "12345678";

    private ServicioRegistro servicioRegistro = null!;
    private RepositorioUsuariosFake repositorioUsuarios = null!;
    private RepositorioTiposUsuarioFake repositorioTiposUsuario = null!;

    [TestInitialize]
    public void Inicializar()
    {
        repositorioUsuarios = new RepositorioUsuariosFake();
        repositorioTiposUsuario = new RepositorioTiposUsuarioFake();

        servicioRegistro = new ServicioRegistro(repositorioUsuarios, repositorioTiposUsuario);
    }

    [TestMethod]
    public void Constructor_RepositorioNulo_LanzaRepositorioNuloExcepcion()
    {
        IRepositorioUsuarios repositorioNulo = null!;

        Assert.ThrowsExactly<RepositorioNuloExcepcion>(
            () => new ServicioRegistro(repositorioNulo, repositorioTiposUsuario));
    }

    [TestMethod]
    public void Constructor_RepositorioDeTiposNulo_LanzaRepositorioNuloExcepcion()
    {
        IRepositorioTiposUsuario repositorioNulo = null!;

        Assert.ThrowsExactly<RepositorioNuloExcepcion>(
            () => new ServicioRegistro(repositorioUsuarios, repositorioNulo));
    }

    [TestMethod]
    public void Registrar_DatosValidos_UsuarioQuedaActivo()
    {
        var usuario = servicioRegistro.Registrar(
            DniValido,
            NombreValido,
            ApellidoValido,
            CorreoValido,
            ContraseñaValida);

        Assert.IsTrue(usuario.Activo);
    }

    [TestMethod]
    public void Registrar_DatosValidos_UsuarioQuedaSinPermisos()
    {
        var usuario = servicioRegistro.Registrar(
            DniValido,
            NombreValido,
            ApellidoValido,
            CorreoValido,
            ContraseñaValida);

        Assert.IsInstanceOfType<SinPermisos>(usuario.Tipo);
    }

    [TestMethod]
    public void Registrar_DatosValidos_UsuarioQuedaConElTipoSinPermisosDelRepositorio()
    {
        var usuario = servicioRegistro.Registrar(
            DniValido,
            NombreValido,
            ApellidoValido,
            CorreoValido,
            ContraseñaValida);

        Assert.AreSame(repositorioTiposUsuario.ObtenerSinPermisos(), usuario.Tipo);
    }

    [TestMethod]
    public void Registrar_DatosValidos_UsuarioSeGuardaEnElRepositorio()
    {
        servicioRegistro.Registrar(
            DniValido,
            NombreValido,
            ApellidoValido,
            CorreoValido,
            ContraseñaValida);

        Assert.IsTrue(repositorioUsuarios.ExisteEmail(CorreoValido));
    }

    [TestMethod]
    public void Registrar_DniYaRegistrado_LanzaDniDuplicadoExcepcion()
    {
        servicioRegistro.Registrar(
            DniValido,
            NombreValido,
            ApellidoValido,
            CorreoValido,
            ContraseñaValida);

        Assert.ThrowsExactly<DniDuplicadoExcepcion>(
            () => servicioRegistro.Registrar(
                DniValido,
                NombreValido,
                ApellidoValido,
                OtroCorreoValido,
                ContraseñaValida));
    }

    [TestMethod]
    public void Registrar_CorreoYaRegistrado_LanzaEmailDuplicadoExcepcion()
    {
        servicioRegistro.Registrar(
            DniValido,
            NombreValido,
            ApellidoValido,
            CorreoValido,
            ContraseñaValida);

        Assert.ThrowsExactly<EmailDuplicadoExcepcion>(
            () => servicioRegistro.Registrar(
                OtroDniValido,
                NombreValido,
                ApellidoValido,
                CorreoValido,
                ContraseñaValida));
    }

    [TestMethod]
    public void Registrar_DniDeUsuarioDesactivado_LanzaDniDuplicadoExcepcion()
    {
        var usuario = servicioRegistro.Registrar(
            DniValido,
            NombreValido,
            ApellidoValido,
            CorreoValido,
            ContraseñaValida);

        usuario.Desactivar();

        Assert.ThrowsExactly<DniDuplicadoExcepcion>(
            () => servicioRegistro.Registrar(
                DniValido,
                NombreValido,
                ApellidoValido,
                OtroCorreoValido,
                ContraseñaValida));
    }

    [TestMethod]
    public void Registrar_DniInvalido_LanzaDniInvalidoExcepcion()
    {
        Assert.ThrowsExactly<DniInvalidoExcepcion>(
            () => servicioRegistro.Registrar(
                DniInvalido,
                NombreValido,
                ApellidoValido,
                CorreoValido,
                ContraseñaValida));
    }

    [TestMethod]
    public void Registrar_DniInvalido_NoGuardaElUsuario()
    {
        Assert.ThrowsExactly<DniInvalidoExcepcion>(
            () => servicioRegistro.Registrar(
                DniInvalido,
                NombreValido,
                ApellidoValido,
                CorreoValido,
                ContraseñaValida));

        Assert.IsFalse(repositorioUsuarios.ExisteEmail(CorreoValido));
    }

    [TestMethod]
    public void Registrar_DniInvalidoYCorreoRepetido_LanzaDniInvalidoExcepcion()
    {
        servicioRegistro.Registrar(
            DniValido,
            NombreValido,
            ApellidoValido,
            CorreoValido,
            ContraseñaValida);

        Assert.ThrowsExactly<DniInvalidoExcepcion>(
            () => servicioRegistro.Registrar(
                DniInvalido,
                NombreValido,
                ApellidoValido,
                CorreoValido,
                ContraseñaValida));
    }
}
