using UCD.Dominio.Excepciones;
using UCD.Dominio.Equipamiento;
using UCD.Dominio.Historial;
using UCD.Dominio.Prestamos;
using UCD.Dominio.Usuarios;
using UCD.Dominio.Usuarios.Tipos;
using UCD.Servicios.Excepciones;
using UCD.Servicios.Historial;
using UCD.Servicios.Tests.Fakes;

namespace UCD.Servicios.Tests.Historial;

[TestClass]
public class ServicioHistorialTest
{
    private readonly DateTime fechaHoraValida = new(2026, 10, 5, 10, 0, 0);
    private readonly Catalogo catalogo = new() { Nombre = "Electrónica" };

    private RepositorioMovimientosFake repositorioMovimientos = null!;
    private ServicioHistorial servicioHistorial = null!;
    private Prestamo prestamo = null!;

    [TestInitialize]
    public void Inicializar()
    {
        repositorioMovimientos = new RepositorioMovimientosFake();
        servicioHistorial = new ServicioHistorial(repositorioMovimientos);
        prestamo = new PrestamoDePrueba().Crear();
    }

    private Usuario CrearUsuarioDeTipo(TipoUsuario tipo)
    {
        var usuario = new Usuario("30000004", "Ana", "Gómez", "ana@ucd.edu.uy", "Clave1234");
        usuario.CambiarTipo(tipo);
        return usuario;
    }

    private static Prestamo CrearPrestamoEn(Catalogo catalogoDelPrestamo)
    {
        var tipo = new TipoEquipamiento { Nombre = "Notebook", DuracionMaximaDias = 5, Categoria = Categoria.Computacion };
        catalogoDelPrestamo.AgregarTipoEquipamiento(tipo);
        var solicitante = new Usuario("12345672", "Juan", "Pérez", "juan@ucd.edu.uy", "Clave1234");
        solicitante.CambiarTipo(new Estudiante());
        return new Prestamo(solicitante, tipo, 1, new DateTime(2026, 10, 1), new CalculadoraDiasHabiles([]));
    }

    [TestMethod]
    public void Constructor_RepositorioNulo_LanzaRepositorioNuloExcepcion()
    {
        IRepositorioMovimientos repositorioNulo = null!;

        Assert.ThrowsExactly<RepositorioNuloExcepcion>(() => new ServicioHistorial(repositorioNulo));
    }

    [TestMethod]
    public void Consultar_Supervisor_DevuelveLosMovimientos()
    {
        var movimiento = new MovimientoSolicitud(fechaHoraValida, prestamo);
        repositorioMovimientos.Agregar(movimiento);

        IReadOnlyList<Movimiento> movimientos = servicioHistorial.Consultar(CrearUsuarioDeTipo(new Supervisor()));

        Assert.Contains(movimiento, movimientos);
    }

    [TestMethod]
    public void Consultar_Estudiante_LanzaUsuarioNoAutorizadoExcepcion()
    {
        var estudiante = CrearUsuarioDeTipo(new Estudiante());

        Assert.ThrowsExactly<UsuarioNoAutorizadoExcepcion>(() => servicioHistorial.Consultar(estudiante));
    }

    [TestMethod]
    public void Consultar_UsuarioNulo_LanzaUsuarioNuloExcepcion()
    {
        Usuario usuarioNulo = null!;

        Assert.ThrowsExactly<UsuarioNuloExcepcion>(() => servicioHistorial.Consultar(usuarioNulo));
    }

    [TestMethod]
    public void Consultar_VariosMovimientos_DevuelveDelMasRecienteAlMasAntiguo()
    {
        var anterior = new MovimientoSolicitud(fechaHoraValida, prestamo);
        var posterior = new MovimientoSolicitud(fechaHoraValida.AddDays(1), prestamo);
        repositorioMovimientos.Agregar(anterior);
        repositorioMovimientos.Agregar(posterior);

        IReadOnlyList<Movimiento> movimientos = servicioHistorial.Consultar(CrearUsuarioDeTipo(new Supervisor()));

        Assert.AreSame(posterior, movimientos[0]);
    }

    [TestMethod]
    public void Consultar_Administrador_DevuelveLosMovimientos()
    {
        repositorioMovimientos.Agregar(new MovimientoSolicitud(fechaHoraValida, prestamo));

        IReadOnlyList<Movimiento> movimientos = servicioHistorial.Consultar(CrearUsuarioDeTipo(new Administrador()));

        Assert.HasCount(1, movimientos);
    }

    [TestMethod]
    public void ConsultarDelCatalogo_MovimientosDeDosCatalogos_DevuelveSoloLosDelElegido()
    {
        var otroCatalogo = new Catalogo { Nombre = "Audiovisuales" };
        var movimientoDelCatalogo = new MovimientoSolicitud(fechaHoraValida, CrearPrestamoEn(catalogo));
        repositorioMovimientos.Agregar(movimientoDelCatalogo);
        repositorioMovimientos.Agregar(new MovimientoSolicitud(fechaHoraValida, CrearPrestamoEn(otroCatalogo)));

        var movimientos = servicioHistorial.ConsultarDelCatalogo(CrearUsuarioDeTipo(new Supervisor()), catalogo);

        CollectionAssert.AreEqual(new List<Movimiento> { movimientoDelCatalogo }, movimientos.ToList());
    }

    [TestMethod]
    public void ConsultarDelCatalogo_Estudiante_LanzaUsuarioNoAutorizadoExcepcion()
    {
        var estudiante = CrearUsuarioDeTipo(new Estudiante());

        Assert.ThrowsExactly<UsuarioNoAutorizadoExcepcion>(() => servicioHistorial.ConsultarDelCatalogo(estudiante, catalogo));
    }

    [TestMethod]
    public void ConsultarDelCatalogo_UsuarioNulo_LanzaUsuarioNuloExcepcion()
    {
        Usuario usuarioNulo = null!;

        Assert.ThrowsExactly<UsuarioNuloExcepcion>(() => servicioHistorial.ConsultarDelCatalogo(usuarioNulo, catalogo));
    }

    [TestMethod]
    public void ConsultarDelCatalogo_CatalogoNulo_LanzaCatalogoNuloExcepcion()
    {
        Catalogo catalogoNulo = null!;

        Assert.ThrowsExactly<CatalogoNuloExcepcion>(
            () => servicioHistorial.ConsultarDelCatalogo(CrearUsuarioDeTipo(new Supervisor()), catalogoNulo));
    }

    [TestMethod]
    public void ConsultarDelCatalogo_CatalogoEliminado_LanzaCatalogoEliminadoExcepcion()
    {
        catalogo.Eliminar();

        Assert.ThrowsExactly<CatalogoEliminadoExcepcion>(
            () => servicioHistorial.ConsultarDelCatalogo(CrearUsuarioDeTipo(new Supervisor()), catalogo));
    }
}
