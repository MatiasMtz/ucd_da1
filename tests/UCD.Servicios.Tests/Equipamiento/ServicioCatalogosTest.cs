using UCD.Dominio.Equipamiento;
using UCD.Dominio.Prestamos;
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
    private const string NombreCatalogoEnMayusculas = "EQUIPAMIENTO UCD";
    private const string OtroNombreCatalogo = "Catálogo Campus Pocitos";
    private const int CantidadCatalogosAgregados = 2;

    private readonly DateTime fechaSolicitud = new(2026, 10, 5, 10, 0, 0);

    private RepositorioCatalogoFake repositorioCatalogo = null!;
    private RepositorioPrestamosFake repositorioPrestamos = null!;
    private ServicioCatalogos servicioCatalogos = null!;

    [TestInitialize]
    public void Inicializar()
    {
        repositorioCatalogo = new RepositorioCatalogoFake();
        repositorioPrestamos = new RepositorioPrestamosFake();
        servicioCatalogos = new ServicioCatalogos(repositorioCatalogo, repositorioPrestamos);
    }

    private Usuario CrearUsuarioDeTipo(TipoUsuario tipo)
    {
        var usuario = new Usuario(DniValido, NombreValido, ApellidoValido, EmailValido, ContrasenaValida);
        usuario.CambiarTipo(tipo);
        return usuario;
    }

    private Catalogo AgregarCatalogo(string nombre)
    {
        var catalogo = new Catalogo { Nombre = nombre };
        repositorioCatalogo.Agregar(catalogo);
        return catalogo;
    }

    private Prestamo AgregarPrestamoSolicitadoEn(Catalogo catalogo)
    {
        var tipo = new TipoEquipamiento { Nombre = "Notebook", DuracionMaximaDias = 5, Categoria = Categoria.Computacion };
        catalogo.AgregarTipoEquipamiento(tipo);
        var prestamo = new Prestamo(CrearUsuarioDeTipo(new Docente()), tipo, 1, fechaSolicitud,
            new CalculadoraDiasHabiles([]));
        repositorioPrestamos.Agregar(prestamo);
        return prestamo;
    }

    [TestMethod]
    public void Constructor_RepositorioNulo_LanzaRepositorioNuloExcepcion()
    {
        IRepositorioCatalogo repositorioNulo = null!;

        Assert.ThrowsExactly<RepositorioNuloExcepcion>(
            () => new ServicioCatalogos(repositorioNulo, repositorioPrestamos));
    }

    [TestMethod]
    public void Eliminar_SupervisorSinPrestamosVigentes_ElCatalogoQuedaEliminado()
    {
        Catalogo catalogo = AgregarCatalogo(NombreCatalogo);

        servicioCatalogos.Eliminar(CrearUsuarioDeTipo(new Supervisor()), catalogo);

        Assert.IsTrue(catalogo.EstaEliminado);
    }

    [TestMethod]
    public void Eliminar_SupervisorSinPrestamosVigentes_GuardaElCatalogo()
    {
        Catalogo catalogo = AgregarCatalogo(NombreCatalogo);

        servicioCatalogos.Eliminar(CrearUsuarioDeTipo(new Supervisor()), catalogo);

        Assert.Contains(catalogo, repositorioCatalogo.CatalogosActualizados);
    }

    [TestMethod]
    public void Constructor_RepositorioPrestamosNulo_LanzaRepositorioNuloExcepcion()
    {
        IRepositorioPrestamos repositorioNulo = null!;

        Assert.ThrowsExactly<RepositorioNuloExcepcion>(
            () => new ServicioCatalogos(repositorioCatalogo, repositorioNulo));
    }

    [TestMethod]
    public void Eliminar_Docente_LanzaUsuarioNoAutorizadoExcepcion()
    {
        Catalogo catalogo = AgregarCatalogo(NombreCatalogo);

        Assert.ThrowsExactly<UsuarioNoAutorizadoExcepcion>(
            () => servicioCatalogos.Eliminar(CrearUsuarioDeTipo(new Docente()), catalogo));
    }

    [TestMethod]
    public void Eliminar_ConPrestamoVigente_LanzaCatalogoConPrestamosVigentesExcepcion()
    {
        Catalogo catalogo = AgregarCatalogo(NombreCatalogo);
        AgregarPrestamoSolicitadoEn(catalogo);

        Assert.ThrowsExactly<CatalogoConPrestamosVigentesExcepcion>(
            () => servicioCatalogos.Eliminar(CrearUsuarioDeTipo(new Supervisor()), catalogo));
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

    [TestMethod]
    public void CambiarNombre_Supervisor_CambiaElNombre()
    {
        var catalogo = AgregarCatalogo(NombreCatalogo);

        servicioCatalogos.CambiarNombre(CrearUsuarioDeTipo(new Supervisor()), catalogo, OtroNombreCatalogo);

        Assert.AreEqual(OtroNombreCatalogo, catalogo.Nombre);
    }

    [TestMethod]
    public void CambiarNombre_Supervisor_GuardaElCatalogo()
    {
        var catalogo = AgregarCatalogo(NombreCatalogo);

        servicioCatalogos.CambiarNombre(CrearUsuarioDeTipo(new Supervisor()), catalogo, OtroNombreCatalogo);

        Assert.Contains(catalogo, repositorioCatalogo.CatalogosActualizados);
    }

    [TestMethod]
    public void CambiarNombre_Docente_LanzaUsuarioNoAutorizadoExcepcion()
    {
        var catalogo = AgregarCatalogo(NombreCatalogo);
        var docente = CrearUsuarioDeTipo(new Docente());

        Assert.ThrowsExactly<UsuarioNoAutorizadoExcepcion>(
            () => servicioCatalogos.CambiarNombre(docente, catalogo, OtroNombreCatalogo));
    }

    [TestMethod]
    public void CambiarNombre_NombreDeOtroCatalogo_LanzaNombreCatalogoDuplicadoExcepcion()
    {
        var catalogo = AgregarCatalogo(NombreCatalogo);
        AgregarCatalogo(OtroNombreCatalogo);
        var supervisor = CrearUsuarioDeTipo(new Supervisor());

        Assert.ThrowsExactly<NombreCatalogoDuplicadoExcepcion>(
            () => servicioCatalogos.CambiarNombre(supervisor, catalogo, OtroNombreCatalogo));
    }

    [TestMethod]
    public void CambiarNombre_MismoNombreConOtrasMayusculas_CambiaElNombre()
    {
        var catalogo = AgregarCatalogo(NombreCatalogo);

        servicioCatalogos.CambiarNombre(CrearUsuarioDeTipo(new Supervisor()), catalogo, NombreCatalogoEnMayusculas);

        Assert.AreEqual(NombreCatalogoEnMayusculas, catalogo.Nombre);
    }

    [TestMethod]
    public void CambiarNombre_SolicitanteNulo_LanzaUsuarioNuloExcepcion()
    {
        var catalogo = AgregarCatalogo(NombreCatalogo);
        Usuario solicitanteNulo = null!;

        Assert.ThrowsExactly<UsuarioNuloExcepcion>(
            () => servicioCatalogos.CambiarNombre(solicitanteNulo, catalogo, OtroNombreCatalogo));
    }

    [TestMethod]
    public void Crear_Docente_LanzaUsuarioNoAutorizadoExcepcion()
    {
        var docente = CrearUsuarioDeTipo(new Docente());

        Assert.ThrowsExactly<UsuarioNoAutorizadoExcepcion>(() => servicioCatalogos.Crear(docente, NombreCatalogo));
    }

    [TestMethod]
    public void Crear_Supervisor_AgregaElCatalogoAlRepositorio()
    {
        servicioCatalogos.Crear(CrearUsuarioDeTipo(new Supervisor()), NombreCatalogo);

        Assert.IsTrue(repositorioCatalogo.ExisteNombre(NombreCatalogo));
    }

    [TestMethod]
    public void Crear_NombreDeOtroCatalogo_LanzaNombreCatalogoDuplicadoExcepcion()
    {
        AgregarCatalogo(NombreCatalogo);
        var supervisor = CrearUsuarioDeTipo(new Supervisor());

        Assert.ThrowsExactly<NombreCatalogoDuplicadoExcepcion>(() => servicioCatalogos.Crear(supervisor, NombreCatalogo));
    }
}
