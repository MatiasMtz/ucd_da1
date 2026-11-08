using UCD.Dominio.Usuarios;
using UCD.Servicios.Auditoria;
using UCD.Servicios.Excepciones;
using UCD.Servicios.Tests.Fakes;

namespace UCD.Servicios.Tests.Auditoria;

[TestClass]
public class ServicioAuditoriaTest
{
    private const string AccionValida = "Solicitud de préstamo";

    private readonly DateTime ahora = new(2026, 11, 8, 10, 30, 0);

    private RepositorioAuditoriaFake repositorio = null!;
    private ServicioAuditoria servicio = null!;
    private Usuario ejecutor = null!;

    [TestInitialize]
    public void Inicializar()
    {
        repositorio = new RepositorioAuditoriaFake();
        servicio = new ServicioAuditoria(repositorio, new RelojFake(ahora));
        ejecutor = new Usuario("12345672", "Ana", "Pérez", "ana@ucd.edu.uy", "Clave1234");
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
}
