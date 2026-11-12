using UCD.Dominio.Usuarios;
using UCD.Dominio.Usuarios.Tipos;
using UCD.Servicios.Excepciones;
using UCD.Servicios.Tests.Fakes;
using UCD.Servicios.Usuarios;

namespace UCD.Servicios.Tests.Usuarios;

[TestClass]
public class ServicioUsuarioRootTest
{
    private const string EmailRoot = "root@ucd.edu.uy";
    private RepositorioTiposUsuarioFake repositorioTiposUsuario = null!;
    private RepositorioUsuariosFake repositorioUsuarios = null!;

    private ServicioUsuarioRoot servicioUsuarioRoot = null!;

    [TestInitialize]
    public void Inicializar()
    {
        repositorioUsuarios = new RepositorioUsuariosFake();
        repositorioTiposUsuario = new RepositorioTiposUsuarioFake();
        servicioUsuarioRoot = new ServicioUsuarioRoot(repositorioUsuarios, repositorioTiposUsuario);
    }

    private ServicioUsuarioRoot CrearServicioSinAdministradorGuardado()
    {
        return new ServicioUsuarioRoot(repositorioUsuarios, new RepositorioTiposUsuarioFake(new SinPermisos()));
    }

    [TestMethod]
    public void Constructor_RepositorioUsuariosNulo_LanzaRepositorioNuloExcepcion()
    {
        IRepositorioUsuarios repositorioNulo = null!;

        Assert.ThrowsExactly<RepositorioNuloExcepcion>(
            () => new ServicioUsuarioRoot(repositorioNulo, repositorioTiposUsuario));
    }

    [TestMethod]
    public void Constructor_RepositorioTiposNulo_LanzaRepositorioNuloExcepcion()
    {
        IRepositorioTiposUsuario repositorioNulo = null!;

        Assert.ThrowsExactly<RepositorioNuloExcepcion>(
            () => new ServicioUsuarioRoot(repositorioUsuarios, repositorioNulo));
    }

    [TestMethod]
    public void CrearSiFalta_SinRoot_AgregaRoot()
    {
        servicioUsuarioRoot.CrearSiFalta();

        Assert.IsTrue(repositorioUsuarios.ExisteEmail(EmailRoot));
    }

    [TestMethod]
    public void CrearSiFalta_SinRoot_RootEsAdministrador()
    {
        servicioUsuarioRoot.CrearSiFalta();

        var root = repositorioUsuarios.ObtenerPorEmail(EmailRoot)!;

        Assert.IsInstanceOfType<Administrador>(root.Tipo);
    }

    [TestMethod]
    public void CrearSiFalta_ConAdministradorGuardado_RootUsaEseTipo()
    {
        var administradorGuardado = repositorioTiposUsuario.ObtenerTodos().OfType<Administrador>().First();

        servicioUsuarioRoot.CrearSiFalta();

        var root = repositorioUsuarios.ObtenerPorEmail(EmailRoot)!;
        Assert.AreSame(administradorGuardado, root.Tipo);
    }

    [TestMethod]
    public void CrearSiFalta_SinAdministradorGuardado_RootEsAdministrador()
    {
        var servicioSinAdministrador = CrearServicioSinAdministradorGuardado();

        servicioSinAdministrador.CrearSiFalta();

        var root = repositorioUsuarios.ObtenerPorEmail(EmailRoot)!;
        Assert.IsInstanceOfType<Administrador>(root.Tipo);
    }

    [TestMethod]
    public void CrearSiFalta_SinAdministradorGuardado_ElTipoTieneDescripcion()
    {
        var servicioSinAdministrador = CrearServicioSinAdministradorGuardado();

        servicioSinAdministrador.CrearSiFalta();

        var root = repositorioUsuarios.ObtenerPorEmail(EmailRoot)!;
        Assert.IsNotNull(root.Tipo.Descripcion);
    }

    [TestMethod]
    public void CrearSiFalta_RootYaExiste_NoLoAgregaDeNuevo()
    {
        servicioUsuarioRoot.CrearSiFalta();

        servicioUsuarioRoot.CrearSiFalta();

        Assert.AreEqual(1, repositorioUsuarios.ObtenerTodos().Count);
    }
}
