using UCD.Dominio.Equipamiento;
using UCD.Dominio.Notificaciones;
using UCD.Dominio.Prestamos;
using UCD.Dominio.Usuarios;
using UCD.Dominio.Usuarios.Tipos;
using UCD.Servicios.Excepciones;
using UCD.Servicios.Notificaciones;
using UCD.Servicios.Tests.Fakes;

namespace UCD.Servicios.Tests.Notificaciones;

[TestClass]
public class ServicioNotificacionesTest
{
    private const int CantidadValida = 1;
    private const int DuracionMaximaDias = 5;

    private readonly DateTime fechaInicio = new(2026, 10, 5, 10, 0, 0);

    private RepositorioNotificacionesFake repositorio = null!;
    private RepositorioPrestamosFake repositorioPrestamos = null!;
    private Usuario solicitante = null!;
    private TipoEquipamiento tipoEquipamiento = null!;

    [TestInitialize]
    public void Inicializar()
    {
        repositorio = new RepositorioNotificacionesFake();
        repositorioPrestamos = new RepositorioPrestamosFake();

        solicitante = new Usuario("12345672", "Juan", "Pérez", "juan@ucd.edu.uy", "Clave1234");
        solicitante.CambiarTipo(new Docente());

        tipoEquipamiento = new TipoEquipamiento
        {
            Nombre = "Notebook",
            DuracionMaximaDias = DuracionMaximaDias,
            Categoria = Categoria.Computacion
        };
        tipoEquipamiento.AgregarUnidadFisica(new UnidadFisica("EQP-0001", "Depósito central", null));
    }

    private ServicioNotificaciones CrearServicioEn(DateTime ahora)
    {
        return new ServicioNotificaciones(repositorio, repositorioPrestamos, new RelojFake(ahora));
    }

    private Prestamo CrearPrestamoActivo()
    {
        var prestamo = new Prestamo(solicitante, tipoEquipamiento, CantidadValida, fechaInicio,
            new CalculadoraDiasHabiles([]));
        prestamo.AsignarUnidades(tipoEquipamiento.UnidadesFisicasEn(EstadoUnidadFisica.Disponible).ToList());
        repositorioPrestamos.Agregar(prestamo);
        return prestamo;
    }

    [TestMethod]
    public void GenerarVencimientos_PrestamoVencido_CreaUnaNotificacionDeVencimiento()
    {
        var prestamo = CrearPrestamoActivo();
        var servicio = CrearServicioEn(prestamo.FechaEsperadaDevolucion.AddDays(1));

        servicio.GenerarVencimientos(solicitante);

        var notificacion = (NotificacionVencimiento)repositorio.ObtenerNoLeidasDe(solicitante).Single();
        Assert.AreSame(prestamo, notificacion.Prestamo);
    }

    [TestMethod]
    public void GenerarVencimientos_PrestamoEnFecha_NoCreaNotificaciones()
    {
        var prestamo = CrearPrestamoActivo();
        var servicio = CrearServicioEn(prestamo.FechaEsperadaDevolucion);

        servicio.GenerarVencimientos(solicitante);

        Assert.IsEmpty(repositorio.ObtenerNoLeidasDe(solicitante));
    }

    [TestMethod]
    public void GenerarVencimientos_PrestamoVencidoDeOtroUsuario_NoLeCreaNotificaciones()
    {
        var prestamo = CrearPrestamoActivo();
        var otroUsuario = new Usuario("45678905", "Sofía", "Rodríguez", "sofia@ucd.edu.uy", "Clave1234");
        var servicio = CrearServicioEn(prestamo.FechaEsperadaDevolucion.AddDays(1));

        servicio.GenerarVencimientos(otroUsuario);

        Assert.IsEmpty(repositorio.ObtenerNoLeidasDe(solicitante));
    }

    [TestMethod]
    public void GenerarVencimientos_YaTieneElVencimientoSinLeer_NoLoDuplica()
    {
        var prestamo = CrearPrestamoActivo();
        var servicio = CrearServicioEn(prestamo.FechaEsperadaDevolucion.AddDays(1));
        servicio.GenerarVencimientos(solicitante);

        servicio.GenerarVencimientos(solicitante);

        Assert.HasCount(1, repositorio.ObtenerNoLeidasDe(solicitante));
    }

    [TestMethod]
    public void GenerarVencimientos_VencimientoLeidoYSigueVencido_CreaUnaNueva()
    {
        var prestamo = CrearPrestamoActivo();
        var servicio = CrearServicioEn(prestamo.FechaEsperadaDevolucion.AddDays(1));
        servicio.GenerarVencimientos(solicitante);
        repositorio.ObtenerNoLeidasDe(solicitante).Single().MarcarComoLeida();

        servicio.GenerarVencimientos(solicitante);

        Assert.HasCount(1, repositorio.ObtenerNoLeidasDe(solicitante));
    }

    [TestMethod]
    public void ListarNoLeidas_NotificacionDelUsuario_LaDevuelve()
    {
        var notificacion = new NotificacionAprobacion(fechaInicio, CrearPrestamoActivo());
        repositorio.Agregar(notificacion);

        var notificaciones = CrearServicioEn(fechaInicio).ListarNoLeidas(solicitante);

        CollectionAssert.AreEqual(new List<Notificacion> { notificacion }, notificaciones.ToList());
    }

    [TestMethod]
    public void MarcarComoLeida_NotificacionPropia_QuedaLeidaYSeGuarda()
    {
        var notificacion = new NotificacionAprobacion(fechaInicio, CrearPrestamoActivo());
        repositorio.Agregar(notificacion);

        CrearServicioEn(fechaInicio).MarcarComoLeida(solicitante, notificacion);

        Assert.IsTrue(notificacion.Leida);
        CollectionAssert.Contains(repositorio.Actualizadas, notificacion);
    }

    [TestMethod]
    public void MarcarComoLeida_NotificacionDeOtroUsuario_LanzaUsuarioNoAutorizadoExcepcion()
    {
        var notificacion = new NotificacionAprobacion(fechaInicio, CrearPrestamoActivo());
        var otroUsuario = new Usuario("45678905", "Sofía", "Rodríguez", "sofia@ucd.edu.uy", "Clave1234");

        Assert.ThrowsExactly<UsuarioNoAutorizadoExcepcion>(
            () => CrearServicioEn(fechaInicio).MarcarComoLeida(otroUsuario, notificacion));
    }

    [TestMethod]
    public void MarcarComoLeida_NotificacionNula_LanzaNotificacionNulaExcepcion()
    {
        Assert.ThrowsExactly<NotificacionNulaExcepcion>(
            () => CrearServicioEn(fechaInicio).MarcarComoLeida(solicitante, null!));
    }

    [TestMethod]
    public void MarcarComoLeida_UsuarioNulo_LanzaUsuarioNuloExcepcion()
    {
        var notificacion = new NotificacionAprobacion(fechaInicio, CrearPrestamoActivo());

        Assert.ThrowsExactly<UsuarioNuloExcepcion>(
            () => CrearServicioEn(fechaInicio).MarcarComoLeida(null!, notificacion));
    }

    [TestMethod]
    public void NotificarAprobacion_PrestamoAprobado_CreaUnaNotificacionDeAprobacionParaElSolicitante()
    {
        var prestamo = CrearPrestamoActivo();

        CrearServicioEn(fechaInicio).NotificarAprobacion(prestamo);

        var notificacion = (NotificacionAprobacion)repositorio.ObtenerNoLeidasDe(solicitante).Single();
        Assert.AreSame(prestamo, notificacion.Prestamo);
    }

    [TestMethod]
    public void NotificarAprobacion_PrestamoAprobado_UsaLaFechaDelReloj()
    {
        var prestamo = CrearPrestamoActivo();
        var ahora = fechaInicio.AddHours(2);

        CrearServicioEn(ahora).NotificarAprobacion(prestamo);

        Assert.AreEqual(ahora, repositorio.ObtenerNoLeidasDe(solicitante).Single().FechaHora);
    }

    [TestMethod]
    public void NotificarRechazo_PrestamoRechazado_CreaUnaNotificacionDeRechazoParaElSolicitante()
    {
        var prestamo = CrearPrestamoActivo();

        CrearServicioEn(fechaInicio).NotificarRechazo(prestamo);

        var notificacion = (NotificacionRechazo)repositorio.ObtenerNoLeidasDe(solicitante).Single();
        Assert.AreSame(prestamo, notificacion.Prestamo);
    }

    [TestMethod]
    public void ListarNoLeidas_UsuarioNulo_LanzaUsuarioNuloExcepcion()
    {
        Assert.ThrowsExactly<UsuarioNuloExcepcion>(() => CrearServicioEn(fechaInicio).ListarNoLeidas(null!));
    }

    [TestMethod]
    public void GenerarVencimientos_UsuarioNulo_LanzaUsuarioNuloExcepcion()
    {
        Assert.ThrowsExactly<UsuarioNuloExcepcion>(() => CrearServicioEn(fechaInicio).GenerarVencimientos(null!));
    }

    [TestMethod]
    public void Constructor_RepositorioNulo_LanzaRepositorioNuloExcepcion()
    {
        Assert.ThrowsExactly<RepositorioNuloExcepcion>(
            () => new ServicioNotificaciones(null!, repositorioPrestamos, new RelojFake(fechaInicio)));
    }

    [TestMethod]
    public void Constructor_RepositorioPrestamosNulo_LanzaRepositorioNuloExcepcion()
    {
        Assert.ThrowsExactly<RepositorioNuloExcepcion>(
            () => new ServicioNotificaciones(repositorio, null!, new RelojFake(fechaInicio)));
    }

    [TestMethod]
    public void Constructor_RelojNulo_LanzaRelojNuloExcepcion()
    {
        Assert.ThrowsExactly<RelojNuloExcepcion>(
            () => new ServicioNotificaciones(repositorio, repositorioPrestamos, null!));
    }
}
