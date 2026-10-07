using UCD.Dominio.Usuarios;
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

    private ServicioRegistro _servicio = null!;

    [TestInitialize]
    public void Inicializar()
    {
        var repositorio = new RepositorioUsuariosFake();

        _servicio = new ServicioRegistro(repositorio);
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
}