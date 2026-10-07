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

    private ServicioRegistro _servicio = null!;
    private RepositorioUsuariosFake repositorioUsuarios = null!;

    [TestInitialize]
    public void Inicializar()
    {
        repositorioUsuarios = new RepositorioUsuariosFake();

        _servicio = new ServicioRegistro(repositorioUsuarios);
    }

    [TestMethod]
    public void Constructor_RepositorioNulo_LanzaRepositorioNuloExcepcion()
    {
        IRepositorioUsuarios repositorioNulo = null!;

        Assert.ThrowsExactly<RepositorioNuloExcepcion>(
            () => new ServicioRegistro(repositorioNulo));
    }

    [TestMethod]
    public void Registrar_DatosValidos_UsuarioQuedaActivo()
    {
        var usuario = _servicio.Registrar(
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
        var usuario = _servicio.Registrar(
            DniValido,
            NombreValido,
            ApellidoValido,
            CorreoValido,
            ContraseñaValida);

        Assert.IsInstanceOfType<SinPermisos>(usuario.Tipo);
    }

    [TestMethod]
    public void Registrar_DatosValidos_UsuarioSeGuardaEnElRepositorio()
    {
        _servicio.Registrar(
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
        _servicio.Registrar(
            DniValido,
            NombreValido,
            ApellidoValido,
            CorreoValido,
            ContraseñaValida);

        Assert.ThrowsExactly<DniDuplicadoExcepcion>(
            () => _servicio.Registrar(
                DniValido,
                NombreValido,
                ApellidoValido,
                OtroCorreoValido,
                ContraseñaValida));
    }

    [TestMethod]
    public void Registrar_CorreoYaRegistrado_LanzaEmailDuplicadoExcepcion()
    {
        _servicio.Registrar(
            DniValido,
            NombreValido,
            ApellidoValido,
            CorreoValido,
            ContraseñaValida);

        Assert.ThrowsExactly<EmailDuplicadoExcepcion>(
            () => _servicio.Registrar(
                OtroDniValido,
                NombreValido,
                ApellidoValido,
                CorreoValido,
                ContraseñaValida));
    }

    [TestMethod]
    public void Registrar_DniDeUsuarioDesactivado_LanzaDniDuplicadoExcepcion()
    {
        var usuario = _servicio.Registrar(
            DniValido,
            NombreValido,
            ApellidoValido,
            CorreoValido,
            ContraseñaValida);

        usuario.Desactivar();

        Assert.ThrowsExactly<DniDuplicadoExcepcion>(
            () => _servicio.Registrar(
                DniValido,
                NombreValido,
                ApellidoValido,
                OtroCorreoValido,
                ContraseñaValida));
    }

    [TestMethod]
    public void Registrar_DniInvalido_NoGuardaElUsuario()
    {
        try
        {
            _servicio.Registrar(
                DniInvalido,
                NombreValido,
                ApellidoValido,
                CorreoValido,
                ContraseñaValida);
        }
        catch (DniInvalidoExcepcion)
        {
        }

        Assert.IsFalse(repositorioUsuarios.ExisteEmail(CorreoValido));
    }
}