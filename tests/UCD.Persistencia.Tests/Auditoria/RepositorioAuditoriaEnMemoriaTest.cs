using UCD.Dominio.Auditoria;
using UCD.Dominio.Usuarios;
using UCD.Persistencia.Auditoria;

namespace UCD.Persistencia.Tests.Auditoria;

[TestClass]
public class RepositorioAuditoriaEnMemoriaTest
{
    private const string AccionValida = AccionesAuditoria.SolicitudPrestamo;

    private readonly DateTime ahora = new(2026, 11, 8, 10, 30, 0);

    private RepositorioAuditoriaEnMemoria repositorio = null!;
    private Usuario ejecutor = null!;
    private Usuario otroEjecutor = null!;

    [TestInitialize]
    public void Inicializar()
    {
        repositorio = new RepositorioAuditoriaEnMemoria();
        ejecutor = new Usuario("12345672", "Ana", "Pérez", "ana@ucd.edu.uy", "Clave1234");
        otroEjecutor = new Usuario("45678905", "Juan", "Gómez", "juan@ucd.edu.uy", "Clave1234");
    }

    [TestMethod]
    public void Consultar_RegistroFueraDelRango_NoLoDevuelve()
    {
        repositorio.Agregar(new RegistroAuditoria(ahora, ejecutor, AccionValida));
        repositorio.Agregar(new RegistroAuditoria(ahora.AddDays(5), ejecutor, AccionValida));

        var registros = repositorio.Consultar(ahora.AddDays(-1), ahora.AddDays(1), null);

        Assert.HasCount(1, registros);
    }

    [TestMethod]
    public void Consultar_ConUsuario_DevuelveSoloLosRegistrosDeEseUsuario()
    {
        repositorio.Agregar(new RegistroAuditoria(ahora, ejecutor, AccionValida));
        repositorio.Agregar(new RegistroAuditoria(ahora, otroEjecutor, AccionValida));

        var registros = repositorio.Consultar(ahora.AddDays(-1), ahora.AddDays(1), ejecutor);

        Assert.HasCount(1, registros);
    }
}
