using UCD.Dominio.Equipamiento;
using UCD.Dominio.Usuarios;
using UCD.Dominio.Usuarios.Tipos;
using UCD.Servicios.Equipamiento;
using UCD.Servicios.Excepciones;
using UCD.Servicios.Tests.Fakes;

namespace UCD.Servicios.Tests.Equipamiento;

[TestClass]
public class ServicioCatalogosTest
{
    private const string DniValido = "12345672";
    private const string NombreValido = "Juan";
    private const string ApellidoValido = "Pérez";
    private const string EmailValido = "juan@ucd.edu.uy";
    private const string ContrasenaValida = "Clave1234";
    private const string NombreCatalogo = "Equipamiento UCD";
    private const string OtroNombreCatalogo = "Catálogo Campus Pocitos";
    private const int CantidadCatalogosAgregados = 2;

    private RepositorioCatalogoFake repositorioCatalogo = null!;
    private ServicioCatalogos servicioCatalogos = null!;

    [TestInitialize]
    public void Inicializar()
    {
        repositorioCatalogo = new RepositorioCatalogoFake();
        servicioCatalogos = new ServicioCatalogos(repositorioCatalogo);
    }

    private Usuario CrearUsuarioDeTipo(TipoUsuario tipo)
    {
        var usuario = new Usuario(DniValido, NombreValido, ApellidoValido, EmailValido, ContrasenaValida);
        usuario.CambiarTipo(tipo);
        return usuario;
    }

    [TestMethod]
    public void Constructor_RepositorioNulo_LanzaRepositorioNuloExcepcion()
    {
        IRepositorioCatalogo repositorioNulo = null!;

        Assert.ThrowsExactly<RepositorioNuloExcepcion>(() => new ServicioCatalogos(repositorioNulo));
    }

    [TestMethod]
    public void Listar_Estudiante_DevuelveLosCatalogosDelRepositorio()
    {
        repositorioCatalogo.Agregar(new Catalogo { Nombre = NombreCatalogo });
        repositorioCatalogo.Agregar(new Catalogo { Nombre = OtroNombreCatalogo });

        IReadOnlyList<Catalogo> catalogos = servicioCatalogos.Listar(CrearUsuarioDeTipo(new Estudiante()));

        Assert.HasCount(CantidadCatalogosAgregados, catalogos);
    }

    [TestMethod]
    public void Listar_UsuarioSinPermisos_LanzaUsuarioNoAutorizadoExcepcion()
    {
        var usuarioSinPermisos = new Usuario(DniValido, NombreValido, ApellidoValido, EmailValido, ContrasenaValida);

        Assert.ThrowsExactly<UsuarioNoAutorizadoExcepcion>(() => servicioCatalogos.Listar(usuarioSinPermisos));
    }

    [TestMethod]
    public void Listar_SolicitanteNulo_LanzaUsuarioNuloExcepcion()
    {
        Usuario solicitanteNulo = null!;

        Assert.ThrowsExactly<UsuarioNuloExcepcion>(() => servicioCatalogos.Listar(solicitanteNulo));
    }
}
