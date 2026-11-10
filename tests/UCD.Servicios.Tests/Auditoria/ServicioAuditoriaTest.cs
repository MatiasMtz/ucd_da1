using UCD.Dominio.Auditoria;
using UCD.Dominio.Usuarios;
using UCD.Dominio.Usuarios.Tipos;
using UCD.Servicios.Auditoria;
using UCD.Servicios.Excepciones;
using UCD.Servicios.Tests.Fakes;

namespace UCD.Servicios.Tests.Auditoria;

[TestClass]
public class ServicioAuditoriaTest
{
    private const string AccionValida = AccionesAuditoria.SolicitudPrestamo;

    private readonly DateTime ahora = new(2026, 11, 8, 10, 30, 0);

    private RepositorioAuditoriaFake repositorio = null!;
    private ServicioAuditoria servicio = null!;
    private Usuario ejecutor = null!;
    private Usuario administrador = null!;

    [TestInitialize]
    public void Inicializar()
    {
        repositorio = new RepositorioAuditoriaFake();
        servicio = new ServicioAuditoria(repositorio, new RelojFake(ahora));
        ejecutor = new Usuario("12345672", "Ana", "Pérez", "ana@ucd.edu.uy", "Clave1234");
        administrador = new Usuario("45678905", "Root", "Sistema", "root@ucd.edu.uy", "Clave1234");
        administrador.CambiarTipo(new Administrador());
    }

    [TestMethod]
    public void Constructor_RepositorioNulo_LanzaRepositorioNuloExcepcion()
    {
        Assert.ThrowsExactly<RepositorioNuloExcepcion>(() => new ServicioAuditoria(null!, new RelojFake(ahora)));
    }

    [TestMethod]
    public void Registrar_AccionValida_GuardaUnRegistro()
    {
        servicio.Registrar(ejecutor, AccionValida);

        Assert.HasCount(1, repositorio.Registros);
    }

    [TestMethod]
    public void Constructor_RelojNulo_LanzaRelojNuloExcepcion()
    {
        Assert.ThrowsExactly<RelojNuloExcepcion>(() => new ServicioAuditoria(repositorio, null!));
    }

    [TestMethod]
    public void Registrar_AccionValida_GuardaLaHoraDelReloj()
    {
        servicio.Registrar(ejecutor, AccionValida);

        Assert.AreEqual(ahora, repositorio.Registros[0].FechaHora);
    }

    [TestMethod]
    public void Consultar_RangoDeFechas_DevuelveSoloLosRegistrosDelRango()
    {
        repositorio.Agregar(new RegistroAuditoria(ahora, ejecutor, AccionValida));
        repositorio.Agregar(new RegistroAuditoria(ahora.AddDays(5), ejecutor, AccionValida));

        var registros = servicio.Consultar(administrador, ahora.AddDays(-1), ahora.AddDays(1), null);

        Assert.HasCount(1, registros);
    }

    [TestMethod]
    public void Consultar_HastaAnteriorADesde_LanzaRangoDeFechasInvalidoExcepcion()
    {
        Assert.ThrowsExactly<RangoDeFechasInvalidoExcepcion>(
            () => servicio.Consultar(administrador, ahora, ahora.AddDays(-1), null));
    }

    [TestMethod]
    public void Consultar_ConUsuario_DevuelveSoloLosRegistrosDeEseUsuario()
    {
        repositorio.Agregar(new RegistroAuditoria(ahora, ejecutor, AccionValida));
        repositorio.Agregar(new RegistroAuditoria(ahora, administrador, AccionValida));

        var registros = servicio.Consultar(administrador, ahora.AddDays(-1), ahora.AddDays(1), ejecutor);

        Assert.HasCount(1, registros);
    }

    [TestMethod]
    public void Consultar_VariosRegistros_DevuelveDelMasRecienteAlMasAntiguo()
    {
        var anterior = new RegistroAuditoria(ahora, ejecutor, AccionValida);
        var posterior = new RegistroAuditoria(ahora.AddHours(1), ejecutor, AccionValida);
        repositorio.Agregar(anterior);
        repositorio.Agregar(posterior);

        var registros = servicio.Consultar(administrador, ahora.AddDays(-1), ahora.AddDays(1), null);

        Assert.AreSame(posterior, registros[0]);
    }

    [TestMethod]
    public void Consultar_SolicitanteSinPermiso_LanzaUsuarioNoAutorizadoExcepcion()
    {
        var sinPermiso = ejecutor;

        Assert.ThrowsExactly<UsuarioNoAutorizadoExcepcion>(
            () => servicio.Consultar(sinPermiso, ahora.AddDays(-1), ahora.AddDays(1), null));
    }

    [TestMethod]
    public void Consultar_SolicitanteNulo_LanzaUsuarioNuloExcepcion()
    {
        Usuario solicitanteNulo = null!;

        Assert.ThrowsExactly<UsuarioNuloExcepcion>(
            () => servicio.Consultar(solicitanteNulo, ahora.AddDays(-1), ahora.AddDays(1), null));
    }

    [TestMethod]
    public void Consultar_RegistroDelUltimoDiaDelRango_LoIncluye()
    {
        repositorio.Agregar(new RegistroAuditoria(ahora, ejecutor, AccionValida));
        var hastaElMismoDia = ahora.Date;

        var registros = servicio.Consultar(administrador, ahora.Date.AddDays(-1), hastaElMismoDia, null);

        Assert.HasCount(1, registros);
    }

    [TestMethod]
    public void Consultar_RegistroDelPrimerDiaAntesDeLaHoraDesde_LoIncluye()
    {
        repositorio.Agregar(new RegistroAuditoria(ahora.AddHours(-2), ejecutor, AccionValida));
        var desdeConHora = ahora;

        var registros = servicio.Consultar(administrador, desdeConHora, ahora.AddDays(1), null);

        Assert.HasCount(1, registros);
    }

    [TestMethod]
    public void Consultar_RegistrosGuardadosDesordenados_DevuelvePrimeroElMasReciente()
    {
        var masReciente = new RegistroAuditoria(ahora.AddHours(2), ejecutor, AccionValida);
        repositorio.Agregar(new RegistroAuditoria(ahora, ejecutor, AccionValida));
        repositorio.Agregar(masReciente);
        repositorio.Agregar(new RegistroAuditoria(ahora.AddHours(1), ejecutor, AccionValida));

        var registros = servicio.Consultar(administrador, ahora.AddDays(-1), ahora.AddDays(1), null);

        Assert.AreSame(masReciente, registros[0]);
    }

    [TestMethod]
    public void Consultar_RegistrosGuardadosDesordenados_DevuelveUltimoElMasAntiguo()
    {
        var masAntiguo = new RegistroAuditoria(ahora, ejecutor, AccionValida);
        repositorio.Agregar(new RegistroAuditoria(ahora.AddHours(1), ejecutor, AccionValida));
        repositorio.Agregar(masAntiguo);
        repositorio.Agregar(new RegistroAuditoria(ahora.AddHours(2), ejecutor, AccionValida));

        var registros = servicio.Consultar(administrador, ahora.AddDays(-1), ahora.AddDays(1), null);

        Assert.AreSame(masAntiguo, registros[2]);
    }
}
