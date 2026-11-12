using UCD.Servicios.Tests.Fakes;
using UCD.Servicios.Usuarios;

namespace UCD.Servicios.Tests.Usuarios;

[TestClass]
public class ServicioUsuarioRootTest
{
    private const string EmailRoot = "root@ucd.edu.uy";

    private ServicioUsuarioRoot servicioUsuarioRoot = null!;
    private RepositorioUsuariosFake repositorioUsuarios = null!;
    private RepositorioTiposUsuarioFake repositorioTiposUsuario = null!;

    [TestInitialize]
    public void Inicializar()
    {
        repositorioUsuarios = new RepositorioUsuariosFake();
        repositorioTiposUsuario = new RepositorioTiposUsuarioFake();
        servicioUsuarioRoot = new ServicioUsuarioRoot(repositorioUsuarios, repositorioTiposUsuario);
    }

    [TestMethod]
    public void CrearSiFalta_SinRoot_AgregaRoot()
    {
        servicioUsuarioRoot.CrearSiFalta();

        Assert.IsTrue(repositorioUsuarios.ExisteEmail(EmailRoot));
    }
}
