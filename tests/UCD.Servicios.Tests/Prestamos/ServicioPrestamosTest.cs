using UCD.Dominio.Auditoria;
using UCD.Dominio.Equipamiento;
using UCD.Dominio.Excepciones;
using UCD.Dominio.Historial;
using UCD.Dominio.Notificaciones;
using UCD.Dominio.Prestamos;
using UCD.Dominio.Usuarios;
using UCD.Dominio.Usuarios.Tipos;
using UCD.Servicios.Auditoria;
using UCD.Servicios.Excepciones;
using UCD.Servicios.Notificaciones;
using UCD.Servicios.Prestamos;
using UCD.Servicios.Tests.Fakes;

namespace UCD.Servicios.Tests.Prestamos;

[TestClass]
public class ServicioPrestamosTest
{
    private const int CantidadValida = 2;
    private const int MaxPrestamosConcurrentesDocente = 3;
    private const int MaxUnidadesPorCatalogoDocente = 40;
    private const string MotivoRechazo = "El equipamiento está reservado para un evento";

    private CalculadoraDiasHabiles calculadora = null!;
    private RelojFake reloj = null!;
    private RepositorioPrestamosFake repositorio = null!;
    private RepositorioMovimientosFake repositorioMovimientos = null!;
    private RepositorioNotificacionesFake repositorioNotificaciones = null!;
    private ServicioNotificaciones servicioNotificaciones = null!;
    private RepositorioAuditoriaFake repositorioAuditoria = null!;
    private ServicioAuditoria servicioAuditoria = null!;
    private ServicioPrestamos servicio = null!;
    private Usuario solicitante = null!;
    private Usuario supervisor = null!;
    private TipoEquipamiento tipoEquipamiento = null!;
    private DateTime fechaInicio;

    [TestInitialize]
    public void Inicializar()
    {
        fechaInicio = new DateTime(2026, 10, 5, 10, 0, 0);
        calculadora = new CalculadoraDiasHabiles([]);
        reloj = new RelojFake(fechaInicio);
        repositorio = new RepositorioPrestamosFake();
        repositorioMovimientos = new RepositorioMovimientosFake();
        repositorioNotificaciones = new RepositorioNotificacionesFake();
        servicioNotificaciones = new ServicioNotificaciones(repositorioNotificaciones, repositorio, reloj);
        repositorioAuditoria = new RepositorioAuditoriaFake();
        servicioAuditoria = new ServicioAuditoria(repositorioAuditoria, reloj);
        servicio = new ServicioPrestamos(repositorio, repositorioMovimientos, servicioNotificaciones, servicioAuditoria, calculadora, reloj);

        solicitante = new Usuario("12345672", "Juan", "Pérez", "juan@ucd.edu.uy", "Clave1234");
        solicitante.CambiarTipo(new Docente());

        tipoEquipamiento = new TipoEquipamiento
        {
            Nombre = "Notebook",
            DuracionMaximaDias = 5,
            Categoria = Categoria.Computacion
        };

        supervisor = new Usuario("23456783", "Ana", "Gómez", "ana@ucd.edu.uy", "Clave1234");
        supervisor.CambiarTipo(new Supervisor());
    }

    private Prestamo SolicitarConAprobacionPrevia()
    {
        tipoEquipamiento.AprobacionPrevia = true;
        return servicio.Solicitar(solicitante, tipoEquipamiento, CantidadValida);
    }

    private RegistroAuditoria RegistroDe(string accion)
    {
        return repositorioAuditoria.Registros.Single(registro => registro.Accion == accion);
    }

    private Prestamo SolicitarYAprobar()
    {
        Prestamo prestamo = SolicitarConAprobacionPrevia();
        servicio.Aprobar(prestamo, supervisor);
        return prestamo;
    }

    private Prestamo SolicitarPorEncimaDelTopeBajado()
    {
        const int MitadDelTope = MaxUnidadesPorCatalogoDocente / 2;
        CrearUnidadesDisponibles(MaxUnidadesPorCatalogoDocente);
        servicio.Solicitar(solicitante, tipoEquipamiento, MitadDelTope);
        tipoEquipamiento.AprobacionPrevia = true;
        Prestamo prestamo = servicio.Solicitar(solicitante, tipoEquipamiento, MitadDelTope);
        solicitante.Tipo.ActualizarTopes(MitadDelTope + 1, MaxPrestamosConcurrentesDocente);
        return prestamo;
    }

    private List<UnidadFisica> CrearUnidadesDisponibles(int cantidad)
    {
        var unidades = Enumerable.Range(1, cantidad)
            .Select(numero => new UnidadFisica($"EQP-{numero:D4}", "Depósito central", null))
            .ToList();

        foreach (var unidad in unidades)
        {
            tipoEquipamiento.AgregarUnidadFisica(unidad);
        }

        return unidades;
    }

    [TestMethod]
    public void Constructor_RepositorioNulo_LanzaRepositorioNuloExcepcion()
    {
        Assert.ThrowsExactly<RepositorioNuloExcepcion>(() => new ServicioPrestamos(null!, repositorioMovimientos, servicioNotificaciones, servicioAuditoria, calculadora, reloj));
    }

    [TestMethod]
    public void Constructor_ServicioAuditoriaNulo_LanzaServicioNuloExcepcion()
    {
        Assert.ThrowsExactly<ServicioNuloExcepcion>(
            () => new ServicioPrestamos(repositorio, repositorioMovimientos, servicioNotificaciones, null!, calculadora,
                reloj));
    }

    [TestMethod]
    public void Constructor_CalculadoraNula_LanzaCalculadoraDiasHabilesNulaExcepcion()
    {
        Assert.ThrowsExactly<CalculadoraDiasHabilesNulaExcepcion>(() => new ServicioPrestamos(repositorio, repositorioMovimientos, servicioNotificaciones, servicioAuditoria, null!, reloj));
    }

    [TestMethod]
    public void Constructor_RelojNulo_LanzaRelojNuloExcepcion()
    {
        Assert.ThrowsExactly<RelojNuloExcepcion>(() => new ServicioPrestamos(repositorio, repositorioMovimientos, servicioNotificaciones, servicioAuditoria, calculadora, null!));
    }

    [TestMethod]
    public void Solicitar_TipoConAprobacionPrevia_QuedaSolicitado()
    {
        tipoEquipamiento.AprobacionPrevia = true;

        Prestamo prestamo = servicio.Solicitar(solicitante, tipoEquipamiento, CantidadValida);

        Assert.AreEqual(EstadoPrestamo.Solicitado, prestamo.Estado);
    }

    [TestMethod]
    public void Solicitar_DatosValidos_FechaInicioEsElMomentoDelReloj()
    {
        tipoEquipamiento.AprobacionPrevia = true;

        Prestamo prestamo = servicio.Solicitar(solicitante, tipoEquipamiento, CantidadValida);

        Assert.AreEqual(reloj.Ahora, prestamo.FechaInicio);
    }

    [TestMethod]
    public void Solicitar_DatosValidos_GuardaElPrestamoEnElRepositorio()
    {
        tipoEquipamiento.AprobacionPrevia = true;

        Prestamo prestamo = servicio.Solicitar(solicitante, tipoEquipamiento, CantidadValida);

        CollectionAssert.Contains(repositorio.ObtenerDeSolicitante(solicitante).ToList(), prestamo);
    }

    [TestMethod]
    public void Solicitar_TipoSinAprobacionConUnidadesDisponibles_QuedaActivo()
    {
        CrearUnidadesDisponibles(CantidadValida);

        Prestamo prestamo = servicio.Solicitar(solicitante, tipoEquipamiento, CantidadValida);

        Assert.AreEqual(EstadoPrestamo.Activo, prestamo.Estado);
    }

    [TestMethod]
    public void Solicitar_TipoSinAprobacionSinUnidadesSuficientes_QuedaRechazado()
    {
        CrearUnidadesDisponibles(CantidadValida - 1);

        Prestamo prestamo = servicio.Solicitar(solicitante, tipoEquipamiento, CantidadValida);

        Assert.AreEqual(EstadoPrestamo.Rechazado, prestamo.Estado);
    }

    [TestMethod]
    public void Solicitar_UsuarioConMaximoDePrestamosVigentes_LanzaLimitePrestamosAlcanzadoExcepcion()
    {
        tipoEquipamiento.AprobacionPrevia = true;
        for (var i = 0; i < MaxPrestamosConcurrentesDocente; i++)
        {
            servicio.Solicitar(solicitante, tipoEquipamiento, CantidadValida);
        }

        Assert.ThrowsExactly<LimitePrestamosAlcanzadoExcepcion>(
            () => servicio.Solicitar(solicitante, tipoEquipamiento, CantidadValida));
    }

    [TestMethod]
    public void Solicitar_UsuarioConMaximoDePrestamosRechazados_QuedaSolicitado()
    {
        for (var i = 0; i < MaxPrestamosConcurrentesDocente; i++)
        {
            servicio.Solicitar(solicitante, tipoEquipamiento, CantidadValida);
        }
        tipoEquipamiento.AprobacionPrevia = true;

        Prestamo prestamo = servicio.Solicitar(solicitante, tipoEquipamiento, CantidadValida);

        Assert.AreEqual(EstadoPrestamo.Solicitado, prestamo.Estado);
    }

    [TestMethod]
    public void Solicitar_UsuarioConMaximoDePrestamosDevueltos_QuedaSolicitado()
    {
        CrearUnidadesDisponibles(CantidadValida * MaxPrestamosConcurrentesDocente);
        for (var i = 0; i < MaxPrestamosConcurrentesDocente; i++)
        {
            Prestamo prestamoActivo = servicio.Solicitar(solicitante, tipoEquipamiento, CantidadValida);
            prestamoActivo.Devolver();
        }
        tipoEquipamiento.AprobacionPrevia = true;

        Prestamo prestamo = servicio.Solicitar(solicitante, tipoEquipamiento, CantidadValida);

        Assert.AreEqual(EstadoPrestamo.Solicitado, prestamo.Estado);
    }

    [TestMethod]
    public void Solicitar_SuperaUnidadesAcumuladasDelCatalogo_LanzaLimiteUnidadesAlcanzadoExcepcion()
    {
        CrearUnidadesDisponibles(MaxUnidadesPorCatalogoDocente - 1);
        servicio.Solicitar(solicitante, tipoEquipamiento, MaxUnidadesPorCatalogoDocente - 1);
        tipoEquipamiento.AprobacionPrevia = true;

        Assert.ThrowsExactly<LimiteUnidadesAlcanzadoExcepcion>(
            () => servicio.Solicitar(solicitante, tipoEquipamiento, CantidadValida));
    }

    [TestMethod]
    public void Solicitar_SolicitudPendienteEnElMismoCatalogo_QuedaSolicitado()
    {
        tipoEquipamiento.AprobacionPrevia = true;
        servicio.Solicitar(solicitante, tipoEquipamiento, MaxUnidadesPorCatalogoDocente - 1);

        Prestamo prestamo = servicio.Solicitar(solicitante, tipoEquipamiento, CantidadValida);

        Assert.AreEqual(EstadoPrestamo.Solicitado, prestamo.Estado);
    }

    [TestMethod]
    public void Solicitar_UnidadesAcumuladasEnOtroCatalogo_QuedaSolicitado()
    {
        var catalogoElectronica = new Catalogo { Nombre = "Electrónica" };
        var catalogoBiotecnologia = new Catalogo { Nombre = "Biotecnología" };
        catalogoElectronica.AgregarTipoEquipamiento(tipoEquipamiento);
        var otroTipo = new TipoEquipamiento
        {
            Nombre = "Microscopio",
            DuracionMaximaDias = 5,
            Categoria = Categoria.Laboratorio,
            AprobacionPrevia = true
        };
        catalogoBiotecnologia.AgregarTipoEquipamiento(otroTipo);
        CrearUnidadesDisponibles(MaxUnidadesPorCatalogoDocente);
        servicio.Solicitar(solicitante, tipoEquipamiento, MaxUnidadesPorCatalogoDocente);

        Prestamo prestamo = servicio.Solicitar(solicitante, otroTipo, CantidadValida);

        Assert.AreEqual(EstadoPrestamo.Solicitado, prestamo.Estado);
    }

    [TestMethod]
    public void Solicitar_UnidadesAcumuladasEnPrestamoRechazado_QuedaSolicitado()
    {
        Prestamo rechazado = SolicitarConAprobacionPrevia();
        servicio.Rechazar(rechazado, supervisor, MotivoRechazo);

        Prestamo prestamo = servicio.Solicitar(solicitante, tipoEquipamiento, MaxUnidadesPorCatalogoDocente);

        Assert.AreEqual(EstadoPrestamo.Solicitado, prestamo.Estado);
    }

    [TestMethod]
    public void Aprobar_TopeDeUnidadesBajadoTrasLaSolicitud_QuedaRechazado()
    {
        Prestamo prestamo = SolicitarPorEncimaDelTopeBajado();

        servicio.Aprobar(prestamo, supervisor);

        Assert.AreEqual(EstadoPrestamo.Rechazado, prestamo.Estado);
    }

    [TestMethod]
    public void Aprobar_TopeDeUnidadesBajadoTrasLaSolicitud_RechazaConElMotivoDelTope()
    {
        Prestamo prestamo = SolicitarPorEncimaDelTopeBajado();

        servicio.Aprobar(prestamo, supervisor);

        Assert.AreEqual("Solicitud rechazada: se supera el máximo de unidades del catálogo", prestamo.MotivoRechazo);
    }

    [TestMethod]
    public void Aprobar_TopeDeUnidadesBajadoTrasLaSolicitud_RegistraElRechazoSinResolutor()
    {
        Prestamo prestamo = SolicitarPorEncimaDelTopeBajado();

        servicio.Aprobar(prestamo, supervisor);

        var movimiento = repositorioMovimientos.ObtenerTodos().OfType<MovimientoRechazo>().Single();
        Assert.IsNull(movimiento.Resolutor);
    }

    [TestMethod]
    public void Solicitar_SolicitanteNulo_LanzaSolicitanteNuloExcepcion()
    {
        Assert.ThrowsExactly<SolicitanteNuloExcepcion>(
            () => servicio.Solicitar(null!, tipoEquipamiento, CantidadValida));
    }

    [TestMethod]
    public void Aprobar_ConUnidadesDisponibles_QuedaActivoConLasUnidadesDisponibles()
    {
        List<UnidadFisica> unidades = CrearUnidadesDisponibles(CantidadValida);
        Prestamo prestamo = SolicitarConAprobacionPrevia();

        servicio.Aprobar(prestamo, supervisor);

        Assert.AreEqual(EstadoPrestamo.Activo, prestamo.Estado);
        CollectionAssert.AreEquivalent(unidades, prestamo.UnidadesAsignadas.ToList());
    }

    [TestMethod]
    public void Aprobar_ResolutorAdministrador_QuedaActivo()
    {
        CrearUnidadesDisponibles(CantidadValida);
        Prestamo prestamo = SolicitarConAprobacionPrevia();
        var administrador = new Usuario("56789016", "Marta", "López", "marta@ucd.edu.uy", "Clave1234");
        administrador.CambiarTipo(new Administrador());

        servicio.Aprobar(prestamo, administrador);

        Assert.AreEqual(EstadoPrestamo.Activo, prestamo.Estado);
    }

    [TestMethod]
    public void Aprobar_SinUnidadesSuficientes_QuedaRechazado()
    {
        CrearUnidadesDisponibles(CantidadValida - 1);
        Prestamo prestamo = SolicitarConAprobacionPrevia();

        servicio.Aprobar(prestamo, supervisor);

        Assert.AreEqual(EstadoPrestamo.Rechazado, prestamo.Estado);
    }

    [TestMethod]
    public void Aprobar_SinUnidadesYResolutorSinPermiso_LanzaUsuarioNoAutorizadoExcepcion()
    {
        Prestamo prestamo = SolicitarConAprobacionPrevia();

        Assert.ThrowsExactly<UsuarioNoAutorizadoExcepcion>(() => servicio.Aprobar(prestamo, solicitante));
    }

    [TestMethod]
    public void Aprobar_ResolutorNulo_LanzaResolutorNuloExcepcion()
    {
        Prestamo prestamo = SolicitarConAprobacionPrevia();

        Assert.ThrowsExactly<ResolutorNuloExcepcion>(() => servicio.Aprobar(prestamo, null!));
    }

    [TestMethod]
    public void Aprobar_PrestamoNulo_LanzaPrestamoNuloExcepcion()
    {
        Assert.ThrowsExactly<PrestamoNuloExcepcion>(() => servicio.Aprobar(null!, supervisor));
    }

    [TestMethod]
    public void Rechazar_DatosValidos_QuedaRechazadoConElMotivo()
    {
        Prestamo prestamo = SolicitarConAprobacionPrevia();

        servicio.Rechazar(prestamo, supervisor, MotivoRechazo);

        Assert.AreEqual(EstadoPrestamo.Rechazado, prestamo.Estado);
        Assert.AreEqual(MotivoRechazo, prestamo.MotivoRechazo);
    }

    [TestMethod]
    public void Rechazar_ResolutorNulo_LanzaResolutorNuloExcepcion()
    {
        Prestamo prestamo = SolicitarConAprobacionPrevia();

        Assert.ThrowsExactly<ResolutorNuloExcepcion>(() => servicio.Rechazar(prestamo, null!, MotivoRechazo));
    }

    [TestMethod]
    public void Rechazar_PrestamoNulo_LanzaPrestamoNuloExcepcion()
    {
        Assert.ThrowsExactly<PrestamoNuloExcepcion>(() => servicio.Rechazar(null!, supervisor, MotivoRechazo));
    }

    [TestMethod]
    public void ListarPendientesDeAprobacion_PrestamosEnVariosEstados_DevuelveSoloLosSolicitados()
    {
        CrearUnidadesDisponibles(CantidadValida);
        Prestamo pendiente = SolicitarConAprobacionPrevia();
        SolicitarYAprobar();

        IReadOnlyList<Prestamo> prestamos = servicio.ListarPendientesDeAprobacion(supervisor);

        CollectionAssert.AreEqual(new List<Prestamo> { pendiente }, prestamos.ToList());
    }

    [TestMethod]
    public void ListarPendientesDeAprobacion_UsuarioSinPermiso_LanzaUsuarioNoAutorizadoExcepcion()
    {
        Assert.ThrowsExactly<UsuarioNoAutorizadoExcepcion>(() => servicio.ListarPendientesDeAprobacion(solicitante));
    }

    [TestMethod]
    public void ListarPendientesDeAprobacion_ResolutorNulo_LanzaResolutorNuloExcepcion()
    {
        Assert.ThrowsExactly<ResolutorNuloExcepcion>(() => servicio.ListarPendientesDeAprobacion(null!));
    }

    [TestMethod]
    public void ListarDeSolicitante_PrestamosDeVariosUsuarios_DevuelveSoloLosDelSolicitante()
    {
        Prestamo propio = SolicitarConAprobacionPrevia();
        var otroSolicitante = new Usuario("45678905", "Sofía", "Rodríguez", "sofia@ucd.edu.uy", "Clave1234");
        otroSolicitante.CambiarTipo(new Estudiante());
        servicio.Solicitar(otroSolicitante, tipoEquipamiento, CantidadValida);

        IReadOnlyList<Prestamo> prestamos = servicio.ListarDeSolicitante(solicitante);

        CollectionAssert.AreEqual(new List<Prestamo> { propio }, prestamos.ToList());
    }

    [TestMethod]
    public void ListarDeSolicitante_SolicitanteNulo_LanzaSolicitanteNuloExcepcion()
    {
        Assert.ThrowsExactly<SolicitanteNuloExcepcion>(() => servicio.ListarDeSolicitante(null!));
    }

    [TestMethod]
    public void Solicitar_TipoSinAprobacionSinUnidadesSuficientes_RechazaConLasCantidades()
    {
        CrearUnidadesDisponibles(CantidadValida - 1);

        Prestamo prestamo = servicio.Solicitar(solicitante, tipoEquipamiento, CantidadValida);

        Assert.AreEqual(
            "Solicitud rechazada: no hay unidades suficientes disponibles (solicitadas: 2, disponibles: 1)",
            prestamo.MotivoRechazo);
    }

    [TestMethod]
    public void Aprobar_SinUnidadesSuficientes_RechazaConLasCantidades()
    {
        CrearUnidadesDisponibles(CantidadValida - 1);
        Prestamo prestamo = SolicitarConAprobacionPrevia();

        servicio.Aprobar(prestamo, supervisor);

        Assert.AreEqual(
            "Solicitud rechazada: no hay unidades suficientes disponibles (solicitadas: 2, disponibles: 1)",
            prestamo.MotivoRechazo);
    }

    [TestMethod]
    public void Constructor_RepositorioMovimientosNulo_LanzaRepositorioNuloExcepcion()
    {
        Assert.ThrowsExactly<RepositorioNuloExcepcion>(
            () => new ServicioPrestamos(repositorio, null!, servicioNotificaciones, servicioAuditoria, calculadora, reloj));
    }

    [TestMethod]
    public void Solicitar_TipoConAprobacionPrevia_RegistraElMovimientoDeSolicitud()
    {
        SolicitarConAprobacionPrevia();

        var movimiento = (MovimientoSolicitud)repositorioMovimientos.ObtenerTodos().Single();
        Assert.AreEqual((reloj.Ahora, solicitante), (movimiento.FechaHora, movimiento.Solicitante));
    }

    [TestMethod]
    public void Solicitar_TipoConAprobacionPrevia_RegistraLaSolicitudEnElLog()
    {
        SolicitarConAprobacionPrevia();

        Assert.AreEqual(AccionesAuditoria.SolicitudPrestamo, repositorioAuditoria.Registros.Single().Accion);
    }

    [TestMethod]
    public void Solicitar_TipoConAprobacionPrevia_RegistraAlSolicitanteComoEjecutor()
    {
        SolicitarConAprobacionPrevia();

        Assert.AreSame(solicitante, repositorioAuditoria.Registros.Single().Ejecutor);
    }

    [TestMethod]
    public void Solicitar_TipoSinAprobacionConUnidadesDisponibles_RegistraLaActivacionDelSistemaEnElLog()
    {
        CrearUnidadesDisponibles(CantidadValida);

        servicio.Solicitar(solicitante, tipoEquipamiento, CantidadValida);

        RegistroAuditoria registro = repositorioAuditoria.Registros.Last();
        Assert.AreEqual((AccionesAuditoria.ActivacionPrestamo, true), (registro.Accion, registro.EsDelSistema));
    }

    [TestMethod]
    public void Solicitar_TipoSinAprobacionSinUnidadesSuficientes_RegistraElRechazoDelSistemaEnElLog()
    {
        servicio.Solicitar(solicitante, tipoEquipamiento, CantidadValida);

        RegistroAuditoria registro = repositorioAuditoria.Registros.Last();
        Assert.AreEqual((AccionesAuditoria.RechazoPrestamo, true), (registro.Accion, registro.EsDelSistema));
    }

    [TestMethod]
    public void Aprobar_ConUnidadesDisponibles_RegistraLaAprobacionDelSupervisorEnElLog()
    {
        CrearUnidadesDisponibles(CantidadValida);

        SolicitarYAprobar();

        RegistroAuditoria registro = RegistroDe(AccionesAuditoria.AprobacionPrestamo);
        Assert.AreSame(supervisor, registro.Ejecutor);
    }

    [TestMethod]
    public void Aprobar_ConUnidadesDisponibles_RegistraLaActivacionDelSupervisorEnElLog()
    {
        CrearUnidadesDisponibles(CantidadValida);

        SolicitarYAprobar();

        RegistroAuditoria registro = RegistroDe(AccionesAuditoria.ActivacionPrestamo);
        Assert.AreSame(supervisor, registro.Ejecutor);
    }

    [TestMethod]
    public void Rechazar_SolicitudPendiente_RegistraElRechazoDelSupervisorEnElLog()
    {
        Prestamo prestamo = SolicitarConAprobacionPrevia();

        servicio.Rechazar(prestamo, supervisor, MotivoRechazo);

        RegistroAuditoria registro = RegistroDe(AccionesAuditoria.RechazoPrestamo);
        Assert.AreSame(supervisor, registro.Ejecutor);
    }

    [TestMethod]
    public void Aprobar_SinUnidadesSuficientes_RegistraElIntentoDelSupervisorEnElLog()
    {
        Prestamo prestamo = SolicitarConAprobacionPrevia();

        servicio.Aprobar(prestamo, supervisor);

        RegistroAuditoria registro = RegistroDe(AccionesAuditoria.IntentoAprobacionPrestamo);
        Assert.AreSame(supervisor, registro.Ejecutor);
    }

    [TestMethod]
    public void Aprobar_TopeDeUnidadesBajadoTrasLaSolicitud_RegistraElIntentoDelSupervisorEnElLog()
    {
        Prestamo prestamo = SolicitarPorEncimaDelTopeBajado();

        servicio.Aprobar(prestamo, supervisor);

        RegistroAuditoria registro = RegistroDe(AccionesAuditoria.IntentoAprobacionPrestamo);
        Assert.AreSame(supervisor, registro.Ejecutor);
    }

    [TestMethod]
    public void Solicitar_TipoConAprobacionPrevia_GuardaElPrestamoAntesQueElMovimiento()
    {
        var movimientosQueVenElPrestamo = new RepositorioMovimientosFake(repositorio);
        servicio = new ServicioPrestamos(repositorio, movimientosQueVenElPrestamo, servicioNotificaciones, servicioAuditoria, calculadora,
            reloj);

        SolicitarConAprobacionPrevia();

        Assert.IsTrue(movimientosQueVenElPrestamo.PrestamoGuardadoAntesDeCadaMovimiento);
    }

    [TestMethod]
    public void Solicitar_TipoSinAprobacionConUnidadesDisponibles_GuardaLasUnidadesAsignadas()
    {
        CrearUnidadesDisponibles(CantidadValida);

        Prestamo prestamo = servicio.Solicitar(solicitante, tipoEquipamiento, CantidadValida);

        Assert.Contains(prestamo, repositorio.Actualizados);
    }

    [TestMethod]
    public void Solicitar_TipoSinAprobacionSinUnidadesSuficientes_GuardaElRechazo()
    {
        Prestamo prestamo = servicio.Solicitar(solicitante, tipoEquipamiento, CantidadValida);

        Assert.Contains(prestamo, repositorio.Actualizados);
    }

    [TestMethod]
    public void Solicitar_TipoSinAprobacionConUnidadesDisponibles_RegistraUnMovimientoDePrestamoPorUnidad()
    {
        List<UnidadFisica> unidades = CrearUnidadesDisponibles(CantidadValida);

        servicio.Solicitar(solicitante, tipoEquipamiento, CantidadValida);

        List<UnidadFisica> unidadesPrestadas = repositorioMovimientos.ObtenerTodos()
            .OfType<MovimientoPrestamo>()
            .Select(movimiento => movimiento.Unidad)
            .ToList();
        CollectionAssert.AreEquivalent(unidades, unidadesPrestadas);
    }

    [TestMethod]
    public void Solicitar_TipoSinAprobacionSinUnidadesSuficientes_RegistraElRechazoSinResolutor()
    {
        CrearUnidadesDisponibles(CantidadValida - 1);

        servicio.Solicitar(solicitante, tipoEquipamiento, CantidadValida);

        var movimiento = repositorioMovimientos.ObtenerTodos().OfType<MovimientoRechazo>().Single();
        Assert.IsNull(movimiento.Resolutor);
    }

    [TestMethod]
    public void Aprobar_ConUnidadesDisponibles_RegistraLaAprobacionConElResolutor()
    {
        CrearUnidadesDisponibles(CantidadValida);

        SolicitarYAprobar();

        var movimiento = repositorioMovimientos.ObtenerTodos().OfType<MovimientoAprobacion>().Single();
        Assert.AreEqual((solicitante, supervisor), (movimiento.Solicitante, movimiento.Resolutor));
    }

    [TestMethod]
    public void Aprobar_SinUnidadesSuficientes_RegistraElRechazoSinResolutor()
    {
        CrearUnidadesDisponibles(CantidadValida - 1);

        SolicitarYAprobar();

        var movimiento = repositorioMovimientos.ObtenerTodos().OfType<MovimientoRechazo>().Single();
        Assert.IsNull(movimiento.Resolutor);
    }

    [TestMethod]
    public void Rechazar_DatosValidos_RegistraElRechazoConElResolutor()
    {
        Prestamo prestamo = SolicitarConAprobacionPrevia();

        servicio.Rechazar(prestamo, supervisor, MotivoRechazo);

        var movimiento = repositorioMovimientos.ObtenerTodos().OfType<MovimientoRechazo>().Single();
        Assert.AreEqual(supervisor, movimiento.Resolutor);
    }

    [TestMethod]
    public void Aprobar_ConUnidadesDisponibles_RegistraUnMovimientoDePrestamoPorUnidadConElResolutor()
    {
        List<UnidadFisica> unidades = CrearUnidadesDisponibles(CantidadValida);

        SolicitarYAprobar();

        List<MovimientoPrestamo> movimientos = repositorioMovimientos.ObtenerTodos()
            .OfType<MovimientoPrestamo>()
            .ToList();
        CollectionAssert.AreEquivalent(unidades, movimientos.Select(movimiento => movimiento.Unidad).ToList());
        Assert.IsTrue(movimientos.All(movimiento => movimiento.Resolutor == supervisor));
    }

    [TestMethod]
    public void Solicitar_UsuarioConMaximoDePrestamosVigentes_NoRegistraMovimientoNuevo()
    {
        tipoEquipamiento.AprobacionPrevia = true;
        for (var i = 0; i < MaxPrestamosConcurrentesDocente; i++)
        {
            servicio.Solicitar(solicitante, tipoEquipamiento, CantidadValida);
        }

        Assert.ThrowsExactly<LimitePrestamosAlcanzadoExcepcion>(
            () => servicio.Solicitar(solicitante, tipoEquipamiento, CantidadValida));

        Assert.HasCount(MaxPrestamosConcurrentesDocente, repositorioMovimientos.ObtenerTodos());
    }

    [TestMethod]
    public void Solicitar_UsuarioConMaximoDePrestamosVigentes_NoGuardaElPrestamo()
    {
        tipoEquipamiento.AprobacionPrevia = true;
        for (var i = 0; i < MaxPrestamosConcurrentesDocente; i++)
        {
            servicio.Solicitar(solicitante, tipoEquipamiento, CantidadValida);
        }

        Assert.ThrowsExactly<LimitePrestamosAlcanzadoExcepcion>(
            () => servicio.Solicitar(solicitante, tipoEquipamiento, CantidadValida));

        Assert.HasCount(MaxPrestamosConcurrentesDocente, repositorio.ObtenerDeSolicitante(solicitante));
    }

    [TestMethod]
    public void ListarDeSolicitante_UsuarioSinPermiso_LanzaUsuarioNoAutorizadoExcepcion()
    {
        Assert.ThrowsExactly<UsuarioNoAutorizadoExcepcion>(() => servicio.ListarDeSolicitante(supervisor));
    }

    [TestMethod]
    public void ContarPrestamosVigentes_UnSolicitadoYUnRechazado_RetornaUno()
    {
        SolicitarConAprobacionPrevia();
        Prestamo rechazado = SolicitarConAprobacionPrevia();
        servicio.Rechazar(rechazado, supervisor, MotivoRechazo);

        int vigentes = servicio.ContarPrestamosVigentes(solicitante);

        Assert.AreEqual(1, vigentes);
    }

    [TestMethod]
    public void ContarUnidadesActivas_PrestamosEnDosCatalogos_SumaSoloLasDelCatalogo()
    {
        var catalogoElectronica = new Catalogo { Nombre = "Electrónica" };
        var catalogoBiotecnologia = new Catalogo { Nombre = "Biotecnología" };
        catalogoElectronica.AgregarTipoEquipamiento(tipoEquipamiento);
        var otroTipo = new TipoEquipamiento
        {
            Nombre = "Microscopio",
            DuracionMaximaDias = 5,
            Categoria = Categoria.Laboratorio
        };
        catalogoBiotecnologia.AgregarTipoEquipamiento(otroTipo);
        otroTipo.AgregarUnidadFisica(new UnidadFisica("MIC-0001", "Laboratorio", null));
        CrearUnidadesDisponibles(CantidadValida * 2);
        servicio.Solicitar(solicitante, tipoEquipamiento, CantidadValida);
        servicio.Solicitar(solicitante, tipoEquipamiento, CantidadValida);
        servicio.Solicitar(solicitante, otroTipo, 1);

        int unidades = servicio.ContarUnidadesActivas(solicitante, catalogoElectronica);

        Assert.AreEqual(CantidadValida * 2, unidades);
    }

    [TestMethod]
    public void ContarUnidadesActivas_UnActivoYUnSolicitado_SumaSoloElActivo()
    {
        CrearUnidadesDisponibles(CantidadValida);
        servicio.Solicitar(solicitante, tipoEquipamiento, CantidadValida);
        SolicitarConAprobacionPrevia();

        int unidades = servicio.ContarUnidadesActivas(solicitante, tipoEquipamiento.Catalogo);

        Assert.AreEqual(CantidadValida, unidades);
    }

    [TestMethod]
    public void Constructor_ServicioNotificacionesNulo_LanzaServicioNuloExcepcion()
    {
        Assert.ThrowsExactly<ServicioNuloExcepcion>(
            () => new ServicioPrestamos(repositorio, repositorioMovimientos, null!, servicioAuditoria, calculadora, reloj));
    }

    [TestMethod]
    public void Aprobar_ConUnidadesDisponibles_NotificaLaAprobacionAlSolicitante()
    {
        CrearUnidadesDisponibles(CantidadValida);
        Prestamo prestamo = SolicitarConAprobacionPrevia();

        servicio.Aprobar(prestamo, supervisor);

        var notificacion = (NotificacionAprobacion)repositorioNotificaciones.ObtenerNoLeidasDe(solicitante).Single();
        Assert.AreSame(prestamo, notificacion.Prestamo);
    }

    [TestMethod]
    public void Rechazar_DatosValidos_NotificaElRechazoAlSolicitante()
    {
        Prestamo prestamo = SolicitarConAprobacionPrevia();

        servicio.Rechazar(prestamo, supervisor, MotivoRechazo);

        var notificacion = (NotificacionRechazo)repositorioNotificaciones.ObtenerNoLeidasDe(solicitante).Single();
        Assert.AreSame(prestamo, notificacion.Prestamo);
    }

    [TestMethod]
    public void Aprobar_SinUnidadesSuficientes_NotificaElRechazoAlSolicitante()
    {
        CrearUnidadesDisponibles(CantidadValida - 1);
        Prestamo prestamo = SolicitarConAprobacionPrevia();

        servicio.Aprobar(prestamo, supervisor);

        Assert.IsInstanceOfType<NotificacionRechazo>(repositorioNotificaciones.ObtenerNoLeidasDe(solicitante).Single());
    }

    [TestMethod]
    public void Aprobar_TopeDeUnidadesBajadoTrasLaSolicitud_NotificaElRechazoAlSolicitante()
    {
        Prestamo prestamo = SolicitarPorEncimaDelTopeBajado();

        servicio.Aprobar(prestamo, supervisor);

        Assert.IsInstanceOfType<NotificacionRechazo>(repositorioNotificaciones.ObtenerNoLeidasDe(solicitante).Single());
    }

    [TestMethod]
    public void Solicitar_TipoSinAprobacionSinUnidadesSuficientes_NotificaElRechazoAlSolicitante()
    {
        servicio.Solicitar(solicitante, tipoEquipamiento, CantidadValida);

        Assert.IsInstanceOfType<NotificacionRechazo>(repositorioNotificaciones.ObtenerNoLeidasDe(solicitante).Single());
    }

    [TestMethod]
    public void Solicitar_TipoSinAprobacionConUnidadesDisponibles_NoNotifica()
    {
        CrearUnidadesDisponibles(CantidadValida);

        servicio.Solicitar(solicitante, tipoEquipamiento, CantidadValida);

        Assert.IsEmpty(repositorioNotificaciones.ObtenerNoLeidasDe(solicitante));
    }

    [TestMethod]
    public void Aprobar_ConUnidadesDisponibles_GuardaLosCambiosDelPrestamo()
    {
        CrearUnidadesDisponibles(CantidadValida);
        Prestamo prestamo = SolicitarConAprobacionPrevia();

        servicio.Aprobar(prestamo, supervisor);

        Assert.Contains(prestamo, repositorio.Actualizados);
    }

    [TestMethod]
    public void Aprobar_ConUnidadesDisponibles_GuardaElPrestamoAntesQueSusMovimientos()
    {
        CrearUnidadesDisponibles(CantidadValida);
        var movimientosQueVenElPrestamo = new RepositorioMovimientosFake(repositorio);
        servicio = new ServicioPrestamos(repositorio, movimientosQueVenElPrestamo, servicioNotificaciones, servicioAuditoria, calculadora,
            reloj);

        SolicitarYAprobar();

        Assert.IsTrue(movimientosQueVenElPrestamo.PrestamoActualizadoAntesDeCadaResolucion);
    }

    [TestMethod]
    public void Aprobar_SinUnidadesSuficientes_GuardaElPrestamoAntesQueElMovimientoDeRechazo()
    {
        var movimientosQueVenElPrestamo = new RepositorioMovimientosFake(repositorio);
        servicio = new ServicioPrestamos(repositorio, movimientosQueVenElPrestamo, servicioNotificaciones, servicioAuditoria, calculadora,
            reloj);

        SolicitarYAprobar();

        Assert.IsTrue(movimientosQueVenElPrestamo.PrestamoActualizadoAntesDeCadaResolucion);
    }

    [TestMethod]
    public void Aprobar_ConUnidadesDisponibles_GuardaElPrestamoAntesQueLaNotificacion()
    {
        CrearUnidadesDisponibles(CantidadValida);
        var notificacionesQueVenElPrestamo = new RepositorioNotificacionesFake(repositorio);
        servicio = new ServicioPrestamos(repositorio, repositorioMovimientos,
            new ServicioNotificaciones(notificacionesQueVenElPrestamo, repositorio, reloj), servicioAuditoria, calculadora, reloj);

        SolicitarYAprobar();

        Assert.IsTrue(notificacionesQueVenElPrestamo.PrestamoActualizadoAntesDeCadaNotificacion);
    }

    [TestMethod]
    public void Aprobar_SinUnidadesSuficientes_GuardaLosCambiosDelPrestamo()
    {
        Prestamo prestamo = SolicitarConAprobacionPrevia();

        servicio.Aprobar(prestamo, supervisor);

        Assert.Contains(prestamo, repositorio.Actualizados);
    }

    [TestMethod]
    public void Rechazar_DatosValidos_GuardaLosCambiosDelPrestamo()
    {
        Prestamo prestamo = SolicitarConAprobacionPrevia();

        servicio.Rechazar(prestamo, supervisor, MotivoRechazo);

        Assert.Contains(prestamo, repositorio.Actualizados);
    }
}
