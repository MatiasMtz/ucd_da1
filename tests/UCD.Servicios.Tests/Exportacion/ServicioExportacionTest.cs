using UCD.Dominio.Devoluciones;
using UCD.Dominio.Equipamiento;
using UCD.Dominio.Historial;
using UCD.Dominio.Usuarios;
using UCD.Dominio.Usuarios.Tipos;
using UCD.Servicios.Excepciones;
using UCD.Servicios.Exportacion;
using UCD.Servicios.Tests.Fakes;
using UCD.Servicios.Tests.Historial;

namespace UCD.Servicios.Tests.Exportacion;

[TestClass]
public class ServicioExportacionTest
{
    private readonly DateTime desde = new(2026, 10, 1);
    private readonly DateTime hasta = new(2026, 10, 31);

    private RepositorioMovimientosFake repositorioMovimientos = null!;
    private RepositorioDevolucionesFake repositorioDevoluciones = null!;
    private GeneradorArchivosFake generadorCsv = null!;
    private GeneradorArchivosFake generadorXlsx = null!;
    private ServicioExportacion servicio = null!;
    private Usuario supervisor = null!;

    [TestInitialize]
    public void Inicializar()
    {
        repositorioMovimientos = new RepositorioMovimientosFake();
        repositorioDevoluciones = new RepositorioDevolucionesFake();
        generadorCsv = new GeneradorArchivosFake("Préstamos.csv");
        generadorXlsx = new GeneradorArchivosFake("Histórico.xlsx");
        servicio = new ServicioExportacion(repositorioMovimientos, repositorioDevoluciones, [generadorCsv, generadorXlsx]);
        supervisor = new Usuario("23456783", "Ana", "Gómez", "ana@ucd.edu.uy", "Clave1234");
        supervisor.CambiarTipo(new Supervisor());
    }

    private Devolucion CrearDevolucion(DateTime fechaHora)
    {
        var prestamo = new PrestamoDePrueba().Crear();
        var unidad = new UnidadFisica("EQP-0001", "Depósito central", null);
        prestamo.TipoEquipamiento.AgregarUnidadFisica(unidad);
        prestamo.AsignarUnidades([unidad]);
        return new Devolucion(prestamo, supervisor, fechaHora,
            [new DetalleDevolucion(unidad, new CondicionSinObservaciones(), null)]);
    }

    [TestMethod]
    public void Constructor_RepositorioMovimientosNulo_LanzaRepositorioNuloExcepcion()
    {
        IRepositorioMovimientos repositorioNulo = null!;

        Assert.ThrowsExactly<RepositorioNuloExcepcion>(
            () => new ServicioExportacion(repositorioNulo, repositorioDevoluciones, [generadorCsv]));
    }

    [TestMethod]
    public void Constructor_RepositorioDevolucionesNulo_LanzaRepositorioNuloExcepcion()
    {
        IRepositorioDevoluciones repositorioNulo = null!;

        Assert.ThrowsExactly<RepositorioNuloExcepcion>(
            () => new ServicioExportacion(repositorioMovimientos, repositorioNulo, [generadorCsv]));
    }

    [TestMethod]
    public void Exportar_UsuarioSinPermiso_LanzaUsuarioNoAutorizadoExcepcion()
    {
        var docente = new Usuario("12345672", "Juan", "Pérez", "juan@ucd.edu.uy", "Clave1234");
        docente.CambiarTipo(new Docente());

        Assert.ThrowsExactly<UsuarioNoAutorizadoExcepcion>(() => servicio.Exportar(docente, desde, hasta));
    }

    [TestMethod]
    public void Exportar_SolicitanteNulo_LanzaUsuarioNuloExcepcion()
    {
        Usuario solicitanteNulo = null!;

        Assert.ThrowsExactly<UsuarioNuloExcepcion>(() => servicio.Exportar(solicitanteNulo, desde, hasta));
    }

    [TestMethod]
    public void Exportar_HastaAnteriorADesde_LanzaRangoDeFechasInvalidoExcepcion()
    {
        Assert.ThrowsExactly<RangoDeFechasInvalidoExcepcion>(() => servicio.Exportar(supervisor, hasta, desde));
    }

    [TestMethod]
    public void Exportar_DosGeneradores_DevuelveLosArchivosDeAmbos()
    {
        var archivos = servicio.Exportar(supervisor, desde, hasta);

        var nombresEsperados = new List<string> { "Préstamos.csv", "Histórico.xlsx" };
        CollectionAssert.AreEqual(nombresEsperados, archivos.Select(archivo => archivo.Nombre).ToList());
    }

    [TestMethod]
    public void Exportar_SolicitudesDentroYFueraDelRango_AlGeneradorLlegaSoloLaDelRango()
    {
        repositorioMovimientos.Agregar(new MovimientoSolicitud(new DateTime(2026, 10, 5, 10, 0, 0), new PrestamoDePrueba().Crear()));
        repositorioMovimientos.Agregar(new MovimientoSolicitud(new DateTime(2026, 11, 5, 10, 0, 0), new PrestamoDePrueba().Crear()));

        servicio.Exportar(supervisor, desde, hasta);

        var tablaDePrestamos = generadorCsv.TablasRecibidas.Single(tabla => tabla.Nombre == "Préstamos");
        Assert.HasCount(1, tablaDePrestamos.Filas);
    }

    [TestMethod]
    public void Exportar_DevolucionesDentroYFueraDelRango_AlGeneradorLlegaSoloLaDelRango()
    {
        repositorioDevoluciones.Agregar(CrearDevolucion(new DateTime(2026, 10, 10, 16, 0, 0)));
        repositorioDevoluciones.Agregar(CrearDevolucion(new DateTime(2026, 11, 10, 16, 0, 0)));

        servicio.Exportar(supervisor, desde, hasta);

        var tablaDeDevoluciones = generadorCsv.TablasRecibidas.Single(tabla => tabla.Nombre == "Devoluciones");
        Assert.HasCount(1, tablaDeDevoluciones.Filas);
    }
}
