using UCD.Dominio.Usuarios;
using UCD.Servicios.Excepciones;
using UCD.Servicios.Tests.Fakes;
using UCD.Servicios.Usuarios;

namespace UCD.Servicios.Tests.Usuarios;

[TestClass]
public class ServicioUsuariosTest
{
    private const string DniValido = "12345672";
    private const string NombreValido = "Juan";
    private const string ApellidoValido = "Pérez";
    private const string EmailValido = "juan@ucd.edu.uy";
    private const string ContraseñaValida = "Clave1234";
    private const string NombreNuevo = "Martina";

    private ServicioUsuarios servicioUsuarios = null!;

    [TestInitialize]
    public void Inicializar()
    {
        servicioUsuarios = new ServicioUsuarios(new RepositorioUsuariosFake());
    }

    private Usuario CrearUsuarioValido()
    {
        return new Usuario(DniValido, NombreValido, ApellidoValido, EmailValido, ContraseñaValida);
    }

    [TestMethod]
    public void Constructor_RepositorioNulo_LanzaRepositorioNuloExcepcion()
    {
        IRepositorioUsuarios repositorioNulo = null!;

        Assert.ThrowsExactly<RepositorioNuloExcepcion>(() => new ServicioUsuarios(repositorioNulo));
    }

    [TestMethod]
    public void ActualizarNombre_UsuarioModificaSusPropiosDatos_ActualizaNombre()
    {
        var usuario = CrearUsuarioValido();

        servicioUsuarios.ActualizarNombre(usuario, usuario, NombreNuevo);

        Assert.AreEqual(NombreNuevo, usuario.Nombre);
    }
}
