using UCD.Dominio.Excepciones;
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
    private const string ContrasenaValida = "Clave1234";
    private const string ContrasenaIncorrecta = "Otra1234";
    private const string EmailInexistente = "nadie@ucd.edu.uy";
    private const string ContrasenaNueva = "Nueva1234";

    private RepositorioUsuariosFake repositorioUsuarios = null!;
    private ServicioAutenticacion servicioAutenticacion = null!;
    private Usuario usuario = null!;

    [TestInitialize]
    public void Inicializar()
    {
        repositorioUsuarios = new RepositorioUsuariosFake();
        servicioAutenticacion = new ServicioAutenticacion(repositorioUsuarios);
        usuario = new Usuario(DniValido, NombreValido, ApellidoValido, EmailValido, ContrasenaValida);
        repositorioUsuarios.Agregar(usuario);
    }

    [TestMethod]
    public void IniciarSesion_CredencialesCorrectas_DevuelveElUsuario()
    {
        Usuario usuarioIngresado = servicioAutenticacion.IniciarSesion(EmailValido, ContrasenaValida);

        Assert.AreSame(usuario, usuarioIngresado);
    }

    [TestMethod]
    public void IniciarSesion_ContrasenaIncorrecta_LanzaCredencialesInvalidasExcepcion()
    {
        Assert.ThrowsExactly<CredencialesInvalidasExcepcion>(
            () => servicioAutenticacion.IniciarSesion(EmailValido, ContrasenaIncorrecta));
    }

    [TestMethod]
    public void IniciarSesion_CorreoInexistente_LanzaCredencialesInvalidasExcepcion()
    {
        Assert.ThrowsExactly<CredencialesInvalidasExcepcion>(
            () => servicioAutenticacion.IniciarSesion(EmailInexistente, ContrasenaValida));
    }

    [TestMethod]
    public void IniciarSesion_UsuarioDesactivado_LanzaCredencialesInvalidasExcepcion()
    {
        usuario.Desactivar();

        Assert.ThrowsExactly<CredencialesInvalidasExcepcion>(
            () => servicioAutenticacion.IniciarSesion(EmailValido, ContrasenaValida));
    }

    [TestMethod]
    public void Constructor_RepositorioNulo_LanzaRepositorioNuloExcepcion()
    {
        IRepositorioUsuarios repositorioNulo = null!;

        Assert.ThrowsExactly<RepositorioNuloExcepcion>(() => new ServicioAutenticacion(repositorioNulo));
    }

    [TestMethod]
    public void CambiarContrasena_ContrasenaActualCorrecta_PermiteIngresarConLaNueva()
    {
        servicioAutenticacion.CambiarContrasena(usuario, ContrasenaValida, ContrasenaNueva);

        Assert.IsTrue(usuario.ContraseñaEsCorrecta(ContrasenaNueva));
    }

    [TestMethod]
    public void CambiarContrasena_ContrasenaActualCorrecta_GuardaElCambioEnElRepositorio()
    {
        servicioAutenticacion.CambiarContrasena(usuario, ContrasenaValida, ContrasenaNueva);

        Assert.Contains(usuario, repositorioUsuarios.Actualizados);
    }

    [TestMethod]
    public void CambiarContrasena_ContrasenaActualIncorrecta_LanzaContraseñaIncorrectaExcepcion()
    {
        Assert.ThrowsExactly<ContraseñaIncorrectaExcepcion>(
            () => servicioAutenticacion.CambiarContrasena(usuario, ContrasenaIncorrecta, ContrasenaNueva));
    }
}
