using UCD.Dominio.Usuarios;
using UCD.Dominio.Usuarios.Tipos;
using UCD.Servicios.Excepciones;
using UCD.Servicios.Tests.Fakes;
using UCD.Servicios.Usuarios;

namespace UCD.Servicios.Tests.Usuarios;

[TestClass]
public class ServicioTiposUsuarioTest
{
    private const string DescripcionValida = "Personal docente que solicita equipamiento para sus clases";
    private const string ImagenPngValida = "iVBORw0KGgo=";
    private const int UnidadesValidas = 5;
    private const int PrestamosValidos = 3;

    private RepositorioTiposUsuarioFake repositorioTipos = null!;
    private ServicioTiposUsuario servicioTipos = null!;

    [TestInitialize]
    public void Inicializar()
    {
        repositorioTipos = new RepositorioTiposUsuarioFake();
        servicioTipos = new ServicioTiposUsuario(repositorioTipos);
    }

    private Usuario CrearUsuarioValido()
    {
        return new Usuario("12345672", "Juan", "Pérez", "juan@ucd.edu.uy", "Clave1234");
    }

    private Usuario CrearAdministrador()
    {
        var administrador = CrearUsuarioValido();
        administrador.CambiarTipo(new Administrador());
        return administrador;
    }

    [TestMethod]
    public void Constructor_RepositorioNulo_LanzaRepositorioNuloExcepcion()
    {
        IRepositorioTiposUsuario repositorioNulo = null!;

        Assert.ThrowsExactly<RepositorioNuloExcepcion>(() => new ServicioTiposUsuario(repositorioNulo));
    }

    [TestMethod]
    public void ActualizarDescripcion_SolicitanteSinPermiso_LanzaUsuarioNoAutorizadoExcepcion()
    {
        var solicitante = CrearUsuarioValido();

        Assert.ThrowsExactly<UsuarioNoAutorizadoExcepcion>(
            () => servicioTipos.ActualizarDescripcion(solicitante, new Docente(), DescripcionValida));
    }

    [TestMethod]
    public void ActualizarDescripcion_Administrador_CambiaLaDescripcionDelTipo()
    {
        var administrador = CrearAdministrador();
        var docente = new Docente();

        servicioTipos.ActualizarDescripcion(administrador, docente, DescripcionValida);

        Assert.AreEqual(DescripcionValida, docente.Descripcion);
    }

    [TestMethod]
    public void ActualizarDescripcion_Administrador_GuardaElTipoEnElRepositorio()
    {
        var administrador = CrearAdministrador();
        var docente = new Docente();

        servicioTipos.ActualizarDescripcion(administrador, docente, DescripcionValida);

        Assert.Contains(docente, repositorioTipos.Actualizados);
    }

    [TestMethod]
    public void ActualizarImagen_SolicitanteSinPermiso_LanzaUsuarioNoAutorizadoExcepcion()
    {
        var solicitante = CrearUsuarioValido();

        Assert.ThrowsExactly<UsuarioNoAutorizadoExcepcion>(
            () => servicioTipos.ActualizarImagen(solicitante, new Docente(), ImagenPngValida));
    }

    [TestMethod]
    public void ActualizarImagen_Administrador_GuardaElTipoConLaImagenNueva()
    {
        var administrador = CrearAdministrador();
        var docente = new Docente();

        servicioTipos.ActualizarImagen(administrador, docente, ImagenPngValida);

        Assert.Contains(docente, repositorioTipos.Actualizados);
    }

    [TestMethod]
    public void ActualizarTopes_SolicitanteSinPermiso_LanzaUsuarioNoAutorizadoExcepcion()
    {
        var solicitante = CrearUsuarioValido();

        Assert.ThrowsExactly<UsuarioNoAutorizadoExcepcion>(
            () => servicioTipos.ActualizarTopes(solicitante, new Docente(), UnidadesValidas, PrestamosValidos));
    }

    [TestMethod]
    public void ActualizarTopes_Administrador_GuardaElTipoConLosTopesNuevos()
    {
        var administrador = CrearAdministrador();
        var docente = new Docente();

        servicioTipos.ActualizarTopes(administrador, docente, UnidadesValidas, PrestamosValidos);

        Assert.Contains(docente, repositorioTipos.Actualizados);
    }

    [TestMethod]
    public void ObtenerTipos_SolicitanteSinPermiso_LanzaUsuarioNoAutorizadoExcepcion()
    {
        var solicitante = CrearUsuarioValido();

        Assert.ThrowsExactly<UsuarioNoAutorizadoExcepcion>(() => servicioTipos.ObtenerTipos(solicitante));
    }

    [TestMethod]
    public void ObtenerTipos_Administrador_DevuelveLosTiposDelRepositorio()
    {
        var administrador = CrearAdministrador();

        var tipos = servicioTipos.ObtenerTipos(administrador);

        Assert.AreSame(repositorioTipos.ObtenerTodos(), tipos);
    }

    [TestMethod]
    public void ObtenerTipos_SolicitanteNulo_LanzaUsuarioNuloExcepcion()
    {
        Usuario solicitanteNulo = null!;

        Assert.ThrowsExactly<UsuarioNuloExcepcion>(() => servicioTipos.ObtenerTipos(solicitanteNulo));
    }

    [TestMethod]
    public void ActualizarDescripcion_SolicitanteNulo_LanzaUsuarioNuloExcepcion()
    {
        Usuario solicitanteNulo = null!;

        Assert.ThrowsExactly<UsuarioNuloExcepcion>(
            () => servicioTipos.ActualizarDescripcion(solicitanteNulo, new Docente(), DescripcionValida));
    }
}
