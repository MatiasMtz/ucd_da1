using UCD.Dominio.Usuarios;
using UCD.Servicios.Excepciones;
using UCD.Servicios.Tests.Fakes;
using UCD.Servicios.Usuarios;

namespace UCD.Servicios.Tests.Usuarios;

[TestClass]
public class ServicioAutenticacionTest
{
    private const string DniValido = "12345672";
    private const string NombreValido = "Juan";
    private const string ApellidoValido = "Pérez";
    private const string EmailValido = "juan@ucd.edu.uy";
    private const string ContraseñaValida = "Clave1234";
    private const string ContraseñaIncorrecta = "Otra1234";
    private const string EmailInexistente = "nadie@ucd.edu.uy";
    private const string ContraseñaNueva = "Nueva1234";

    private RepositorioUsuariosFake repositorioUsuarios = null!;
    private ServicioAutenticacion servicioAutenticacion = null!;
    private Usuario usuario = null!;

    [TestInitialize]
    public void Inicializar()
    {
        repositorioUsuarios = new RepositorioUsuariosFake();
        servicioAutenticacion = new ServicioAutenticacion(repositorioUsuarios);
        usuario = new Usuario(DniValido, NombreValido, ApellidoValido, EmailValido, ContraseñaValida);
        repositorioUsuarios.Agregar(usuario);
    }

    [TestMethod]
    public void IniciarSesion_CredencialesCorrectas_DevuelveElUsuario()
    {
        var usuarioIngresado = servicioAutenticacion.IniciarSesion(EmailValido, ContraseñaValida);

        Assert.AreSame(usuario, usuarioIngresado);
    }

    [TestMethod]
    public void IniciarSesion_ContraseñaIncorrecta_LanzaCredencialesInvalidasExcepcion()
    {
        Assert.ThrowsExactly<CredencialesInvalidasExcepcion>(
            () => servicioAutenticacion.IniciarSesion(EmailValido, ContraseñaIncorrecta));
    }

    [TestMethod]
    public void IniciarSesion_CorreoInexistente_LanzaCredencialesInvalidasExcepcion()
    {
        Assert.ThrowsExactly<CredencialesInvalidasExcepcion>(
            () => servicioAutenticacion.IniciarSesion(EmailInexistente, ContraseñaValida));
    }

    [TestMethod]
    public void IniciarSesion_UsuarioDesactivado_LanzaCredencialesInvalidasExcepcion()
    {
        usuario.Desactivar();

        Assert.ThrowsExactly<CredencialesInvalidasExcepcion>(
            () => servicioAutenticacion.IniciarSesion(EmailValido, ContraseñaValida));
    }

    [TestMethod]
    public void Constructor_RepositorioNulo_LanzaRepositorioNuloExcepcion()
    {
        IRepositorioUsuarios repositorioNulo = null!;

        Assert.ThrowsExactly<RepositorioNuloExcepcion>(() => new ServicioAutenticacion(repositorioNulo));
    }

    [TestMethod]
    public void CambiarContraseña_ContraseñaActualCorrecta_PermiteIngresarConLaNueva()
    {
        servicioAutenticacion.CambiarContraseña(usuario, ContraseñaValida, ContraseñaNueva);

        Assert.AreSame(usuario, servicioAutenticacion.IniciarSesion(EmailValido, ContraseñaNueva));
    }
}
