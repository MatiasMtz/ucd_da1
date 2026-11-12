using UCD.Dominio.Auditoria;
using UCD.Dominio.Devoluciones;
using UCD.Dominio.Equipamiento;
using UCD.Dominio.Excepciones;
using UCD.Dominio.Historial;
using UCD.Dominio.Prestamos;
using UCD.Dominio.Usuarios;
using UCD.Dominio.Usuarios.Tipos;
using UCD.Servicios.Auditoria;
using UCD.Servicios.Devoluciones;
using UCD.Servicios.Excepciones;
using UCD.Servicios.Tests.Fakes;

namespace UCD.Servicios.Tests.Devoluciones;

[TestClass]
public class ServicioDevolucionesTest
{
    private const string UbicacionValida = "Depósito Central";

    private readonly DateTime ahora = new(2026, 10, 7, 9, 0, 0);

    private RepositorioDevolucionesFake repositorioDevoluciones = null!;
    private RepositorioMovimientosFake repositorioMovimientos = null!;
    private RepositorioPrestamosFake repositorioPrestamos = null!;
    private RepositorioAuditoriaFake repositorioAuditoria = null!;
    private ServicioAuditoria servicioAuditoria = null!;
    private ServicioDevoluciones servicioDevoluciones = null!;
    private Usuario funcionario = null!;
    private Prestamo prestamo = null!;
    private UnidadFisica unidad = null!;
    private DateTime fechaInicio;

    [TestInitialize]
    public void Inicializar()
    {
        repositorioDevoluciones = new RepositorioDevolucionesFake();
        repositorioMovimientos = new RepositorioMovimientosFake();
        repositorioPrestamos = new RepositorioPrestamosFake();
        repositorioAuditoria = new RepositorioAuditoriaFake();
        servicioAuditoria = new ServicioAuditoria(repositorioAuditoria, new RelojFake(ahora));
        servicioDevoluciones = new ServicioDevoluciones(repositorioDevoluciones, repositorioMovimientos,
            repositorioPrestamos, servicioAuditoria);

        var solicitante = new Usuario("12345672", "Juan", "Pérez", "juan@ucd.edu.uy", "Clave1234");
        solicitante.CambiarTipo(new Docente());
        funcionario = new Usuario("30000004", "Ana", "Gómez", "ana@ucd.edu.uy", "Clave1234");
        funcionario.CambiarTipo(new FuncionarioCentroEquipamiento());

        var tipo = new TipoEquipamiento { Nombre = "Notebook", DuracionMaximaDias = 5, Categoria = Categoria.Computacion };
        unidad = new UnidadFisica("NTB-0001", UbicacionValida, null);
        tipo.AgregarUnidadFisica(unidad);

        fechaInicio = new DateTime(2026, 10, 5, 10, 0, 0);
        prestamo = new Prestamo(solicitante, tipo, 1, fechaInicio, new CalculadoraDiasHabiles([]));
        prestamo.AsignarUnidades([unidad]);
    }

    private Prestamo CrearPrestamoSolicitado()
    {
        var docente = new Usuario("45678905", "Luis", "Díaz", "luis@ucd.edu.uy", "Clave1234");
        docente.CambiarTipo(new Docente());
        return new Prestamo(docente, prestamo.TipoEquipamiento, 1, fechaInicio, new CalculadoraDiasHabiles([]));
    }

    private List<DetalleDevolucion> DetallesSinObservaciones()
    {
        return [new DetalleDevolucion(unidad, new CondicionSinObservaciones(), null)];
    }

    [TestMethod]
    public void Constructor_RepositorioNulo_LanzaRepositorioNuloExcepcion()
    {
        IRepositorioDevoluciones repositorioNulo = null!;

        Assert.ThrowsExactly<RepositorioNuloExcepcion>(() => new ServicioDevoluciones(repositorioNulo, repositorioMovimientos,
            repositorioPrestamos, servicioAuditoria));
    }

    [TestMethod]
    public void Constructor_RepositorioMovimientosNulo_LanzaRepositorioNuloExcepcion()
    {
        IRepositorioMovimientos repositorioNulo = null!;

        Assert.ThrowsExactly<RepositorioNuloExcepcion>(
            () => new ServicioDevoluciones(repositorioDevoluciones, repositorioNulo, repositorioPrestamos,
                servicioAuditoria));
    }

    [TestMethod]
    public void Constructor_ServicioAuditoriaNulo_LanzaServicioNuloExcepcion()
    {
        IServicioAuditoria servicioNulo = null!;

        Assert.ThrowsExactly<ServicioNuloExcepcion>(
            () => new ServicioDevoluciones(repositorioDevoluciones, repositorioMovimientos, repositorioPrestamos,
                servicioNulo));
    }

    [TestMethod]
    public void Registrar_DatosValidos_RegistraLaDevolucionEnElLogANombreDeQuienLaRegistra()
    {
        servicioDevoluciones.Registrar(funcionario, prestamo, fechaInicio.AddDays(2), DetallesSinObservaciones());

        RegistroAuditoria registro = repositorioAuditoria.Registros.Single();
        Assert.AreEqual((AccionesAuditoria.Devolucion, funcionario), (registro.Accion, registro.Ejecutor));
    }

    [TestMethod]
    public void Registrar_DatosValidos_GuardaLosCambiosDelPrestamo()
    {
        servicioDevoluciones.Registrar(funcionario, prestamo, fechaInicio.AddDays(2), DetallesSinObservaciones());

        Assert.Contains(prestamo, repositorioPrestamos.Actualizados);
    }

    [TestMethod]
    public void Registrar_DatosValidos_GuardaElPrestamoAntesQueLaDevolucion()
    {
        var devolucionesQueVenElPrestamo = new RepositorioDevolucionesFake(repositorioPrestamos);
        var servicio = new ServicioDevoluciones(devolucionesQueVenElPrestamo, repositorioMovimientos,
            repositorioPrestamos, servicioAuditoria);

        servicio.Registrar(funcionario, prestamo, fechaInicio.AddDays(2), DetallesSinObservaciones());

        Assert.IsTrue(devolucionesQueVenElPrestamo.PrestamoActualizadoAntesDeAgregar);
    }

    [TestMethod]
    public void Registrar_DatosValidos_GuardaLaDevolucion()
    {
        Devolucion devolucion = servicioDevoluciones.Registrar(funcionario, prestamo, fechaInicio.AddDays(2),
            DetallesSinObservaciones());

        Assert.Contains(devolucion, repositorioDevoluciones.ObtenerTodas());
    }

    [TestMethod]
    public void Registrar_DatosValidos_GuardaLaFechaQueAnotaElRegistrador()
    {
        var fechaEfectiva = fechaInicio.AddDays(4);

        Devolucion devolucion = servicioDevoluciones.Registrar(funcionario, prestamo, fechaEfectiva,
            DetallesSinObservaciones());

        Assert.AreEqual(fechaEfectiva, devolucion.FechaHora);
    }

    [TestMethod]
    public void Registrar_RegistradorSinPermiso_NoGuardaLaDevolucion()
    {
        var docente = new Usuario("45678905", "Luis", "Díaz", "luis@ucd.edu.uy", "Clave1234");
        docente.CambiarTipo(new Docente());

        Assert.ThrowsExactly<UsuarioNoHabilitadoExcepcion>(() => servicioDevoluciones.Registrar(docente, prestamo,
            fechaInicio.AddDays(2), DetallesSinObservaciones()));

        Assert.IsEmpty(repositorioDevoluciones.ObtenerTodas());
    }

    [TestMethod]
    public void Registrar_DatosValidos_RegistraUnMovimientoDeDevolucionPorUnidad()
    {
        var fechaEfectiva = fechaInicio.AddDays(2);

        servicioDevoluciones.Registrar(funcionario, prestamo, fechaEfectiva, DetallesSinObservaciones());

        var movimiento = (MovimientoDevolucion)repositorioMovimientos.ObtenerTodos().Single();
        Assert.AreSame(unidad, movimiento.Unidad);
    }

    [TestMethod]
    public void Registrar_DatosValidos_ElMovimientoTieneLaFechaYElSolicitante()
    {
        var fechaEfectiva = fechaInicio.AddDays(2);

        servicioDevoluciones.Registrar(funcionario, prestamo, fechaEfectiva, DetallesSinObservaciones());

        Movimiento movimiento = repositorioMovimientos.ObtenerTodos().Single();
        Assert.AreEqual((fechaEfectiva, prestamo.Solicitante), (movimiento.FechaHora, movimiento.Solicitante));
    }

    [TestMethod]
    public void Registrar_RegistradorSinPermiso_NoRegistraMovimientos()
    {
        var docente = new Usuario("45678905", "Luis", "Díaz", "luis@ucd.edu.uy", "Clave1234");
        docente.CambiarTipo(new Docente());

        Assert.ThrowsExactly<UsuarioNoHabilitadoExcepcion>(() => servicioDevoluciones.Registrar(docente, prestamo,
            fechaInicio.AddDays(2), DetallesSinObservaciones()));

        Assert.IsEmpty(repositorioMovimientos.ObtenerTodos());
    }

    [TestMethod]
    public void ListarPrestamosActivos_Funcionario_DevuelveSoloLosActivos()
    {
        repositorioPrestamos.Agregar(prestamo);
        repositorioPrestamos.Agregar(CrearPrestamoSolicitado());

        IReadOnlyList<Prestamo> activos = servicioDevoluciones.ListarPrestamosActivos(funcionario);

        Assert.AreSame(prestamo, activos.Single());
    }

    [TestMethod]
    public void ListarPrestamosActivos_Docente_LanzaUsuarioNoAutorizadoExcepcion()
    {
        var docente = new Usuario("45678905", "Luis", "Díaz", "luis@ucd.edu.uy", "Clave1234");
        docente.CambiarTipo(new Docente());

        Assert.ThrowsExactly<UsuarioNoAutorizadoExcepcion>(() => servicioDevoluciones.ListarPrestamosActivos(docente));
    }

    [TestMethod]
    public void Constructor_RepositorioPrestamosNulo_LanzaRepositorioNuloExcepcion()
    {
        IRepositorioPrestamos repositorioNulo = null!;

        Assert.ThrowsExactly<RepositorioNuloExcepcion>(
            () => new ServicioDevoluciones(repositorioDevoluciones, repositorioMovimientos, repositorioNulo,
                servicioAuditoria));
    }

    [TestMethod]
    public void ListarPrestamosActivos_UsuarioNulo_LanzaUsuarioNuloExcepcion()
    {
        Usuario usuarioNulo = null!;

        Assert.ThrowsExactly<UsuarioNuloExcepcion>(() => servicioDevoluciones.ListarPrestamosActivos(usuarioNulo));
    }
}
