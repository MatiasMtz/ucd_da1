using UCD.Dominio.Usuarios;
using UCD.Persistencia.Usuarios;

namespace UCD.Persistencia.Tests.Usuarios;

[TestClass]
public class RepositorioUsuariosEnMemoriaTest
{
    private const string DniValido = "12345672";
    private const string NombreValido = "Federica";
    private const string ApellidoValido = "Aguilera";
    private const string CorreoValido = "federica@email.com";
    private const string CorreoValidoEnMayusculas = "FEDERICA@email.com";
    private const string ContraseñaValida = "Password123";

    private RepositorioUsuariosEnMemoria repositorio = null!;

    [TestInitialize]
    public void Inicializar()
    {
        repositorio = new RepositorioUsuariosEnMemoria();
    }

    [TestMethod]
    public void ExisteEmail_RepositorioVacio_DevuelveFalse()
    {
        Assert.IsFalse(repositorio.ExisteEmail(CorreoValido));
    }

    [TestMethod]
    public void ExisteEmail_UsuarioAgregado_DevuelveTrue()
    {
        var usuario = CrearUsuarioValido();

        repositorio.Agregar(usuario);

        Assert.IsTrue(repositorio.ExisteEmail(CorreoValido));
    }

    [TestMethod]
    public void ExisteEmail_MismoCorreoConOtrasMayusculas_DevuelveTrue()
    {
        repositorio.Agregar(CrearUsuarioValido());

        Assert.IsTrue(repositorio.ExisteEmail(CorreoValidoEnMayusculas));
    }

    [TestMethod]
    public void ExisteDni_RepositorioVacio_DevuelveFalse()
    {
        Assert.IsFalse(repositorio.ExisteDni(DniValido));
    }

    [TestMethod]
    public void ExisteDni_UsuarioAgregado_DevuelveTrue()
    {
        var usuario = CrearUsuarioValido();

        repositorio.Agregar(usuario);

        Assert.IsTrue(repositorio.ExisteDni(DniValido));
    }

    [TestMethod]
    public void ObtenerPorEmail_UsuarioAgregado_DevuelveElUsuario()
    {
        var usuario = CrearUsuarioValido();
        repositorio.Agregar(usuario);

        Usuario? usuarioObtenido = repositorio.ObtenerPorEmail(CorreoValido);

        Assert.AreSame(usuario, usuarioObtenido);
    }

    [TestMethod]
    public void ObtenerPorEmail_CorreoInexistente_DevuelveNulo()
    {
        Usuario? usuarioObtenido = repositorio.ObtenerPorEmail(CorreoValido);

        Assert.IsNull(usuarioObtenido);
    }

    [TestMethod]
    public void ObtenerTodos_UsuarioAgregado_LoIncluye()
    {
        var usuario = CrearUsuarioValido();
        repositorio.Agregar(usuario);

        IReadOnlyList<Usuario> usuarios = repositorio.ObtenerTodos();

        Assert.Contains(usuario, usuarios);
    }

    private Usuario CrearUsuarioValido()
    {
        return new Usuario(
            DniValido,
            NombreValido,
            ApellidoValido,
            CorreoValido,
            ContraseñaValida);
    }
}
