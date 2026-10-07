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
    private const string ContraseñaValida = "Password123";

    private RepositorioUsuariosEnMemoria _repositorio = null!;

    [TestInitialize]
    public void Inicializar()
    {
        _repositorio = new RepositorioUsuariosEnMemoria();
    }

    [TestMethod]
    public void ExisteEmail_RepositorioVacio_DevuelveFalse()
    {
        Assert.IsFalse(_repositorio.ExisteEmail(CorreoValido));
    }

    [TestMethod]
    public void ExisteEmail_UsuarioAgregado_DevuelveTrue()
    {
        var usuario = new Usuario(
            DniValido,
            NombreValido,
            ApellidoValido,
            CorreoValido,
            ContraseñaValida);

        _repositorio.Agregar(usuario);

        Assert.IsTrue(_repositorio.ExisteEmail(CorreoValido));
    }

    [TestMethod]
    public void ExisteDni_RepositorioVacio_DevuelveFalse()
    {
        Assert.IsFalse(_repositorio.ExisteDni(DniValido));
    }

    [TestMethod]
    public void ExisteDni_UsuarioAgregado_DevuelveTrue()
    {
        var usuario = new Usuario(
            DniValido,
            NombreValido,
            ApellidoValido,
            CorreoValido,
            ContraseñaValida);

        _repositorio.Agregar(usuario);

        Assert.IsTrue(_repositorio.ExisteDni(DniValido));
    }
}