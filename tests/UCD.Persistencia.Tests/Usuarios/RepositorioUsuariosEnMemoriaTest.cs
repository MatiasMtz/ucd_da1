using UCD.Dominio.Usuarios;
using UCD.Dominio.Usuarios.Tipos;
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
    private const string OtroDniValido = "45678905";
    private const string OtroCorreoValido = "ana@email.com";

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

    [TestMethod]
    public void ContarActivosDelTipo_UsuarioDeOtroTipo_NoLoCuenta()
    {
        var administrador = new Administrador();
        var usuario = CrearUsuarioValido();
        usuario.CambiarTipo(administrador);
        repositorio.Agregar(usuario);
        var otroUsuario = CrearOtroUsuario();
        otroUsuario.CambiarTipo(new Docente());
        repositorio.Agregar(otroUsuario);

        var cantidad = repositorio.ContarActivosDelTipo(administrador);

        Assert.AreEqual(1, cantidad);
    }

    [TestMethod]
    public void ContarActivosDelTipo_UsuarioDesactivadoDelTipo_NoLoCuenta()
    {
        var administrador = new Administrador();
        var usuario = CrearUsuarioValido();
        usuario.CambiarTipo(administrador);
        repositorio.Agregar(usuario);
        var otroUsuario = CrearOtroUsuario();
        otroUsuario.CambiarTipo(administrador);
        otroUsuario.Desactivar();
        repositorio.Agregar(otroUsuario);

        var cantidad = repositorio.ContarActivosDelTipo(administrador);

        Assert.AreEqual(1, cantidad);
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

    private Usuario CrearOtroUsuario()
    {
        return new Usuario(
            OtroDniValido,
            NombreValido,
            ApellidoValido,
            OtroCorreoValido,
            ContraseñaValida);
    }
}
