using UCD.Dominio.Auditoria;
using UCD.Dominio.Usuarios;
using UCD.Dominio.Usuarios.Tipos;
using UCD.Persistencia.Auditoria;

namespace UCD.Persistencia.Tests.Auditoria;

[TestClass]
public class RepositorioAuditoriaBaseDeDatosTest
{
    private const string AccionValida = AccionesAuditoria.SolicitudPrestamo;
    private const string DniEjecutor = "12345672";
    private const string DniOtroEjecutor = "45678905";

    private readonly DateTime ahora = new(2026, 11, 8, 10, 30, 0);

    private ContextoUCD contexto = null!;
    private RepositorioAuditoriaBaseDeDatos repositorio = null!;

    [TestInitialize]
    public void Inicializar()
    {
        contexto = ContextoEnMemoria.Crear();
        repositorio = new RepositorioAuditoriaBaseDeDatos(contexto);
    }

    [TestCleanup]
    public void Limpiar()
    {
        contexto.Dispose();
    }

    [TestMethod]
    public void Agregar_RegistroConEjecutor_SeRecuperaConSuEjecutor()
    {
        var ejecutor = GuardarUsuario(DniEjecutor, "ana@ucd.edu.uy");

        repositorio.Agregar(new RegistroAuditoria(ahora, ejecutor, AccionValida));
        contexto.ChangeTracker.Clear();

        var registros = repositorio.Consultar(ahora.AddDays(-1), ahora.AddDays(1), null);

        Assert.AreEqual(DniEjecutor, registros.FirstOrDefault()?.Ejecutor?.Dni);
    }

    [TestMethod]
    public void Consultar_ConUsuario_DevuelveSoloLosRegistrosDeEseUsuario()
    {
        var ejecutor = GuardarUsuario(DniEjecutor, "ana@ucd.edu.uy");
        var otroEjecutor = GuardarUsuario(DniOtroEjecutor, "juan@ucd.edu.uy");
        repositorio.Agregar(new RegistroAuditoria(ahora, ejecutor, AccionValida));
        repositorio.Agregar(new RegistroAuditoria(ahora, otroEjecutor, AccionValida));
        contexto.ChangeTracker.Clear();

        var registros = repositorio.Consultar(ahora.AddDays(-1), ahora.AddDays(1), ejecutor);

        Assert.HasCount(1, registros);
    }

    [TestMethod]
    public void Consultar_RegistroFueraDelRango_NoLoDevuelve()
    {
        var ejecutor = GuardarUsuario(DniEjecutor, "ana@ucd.edu.uy");
        repositorio.Agregar(new RegistroAuditoria(ahora, ejecutor, AccionValida));
        repositorio.Agregar(new RegistroAuditoria(ahora.AddDays(-5), ejecutor, AccionValida));
        contexto.ChangeTracker.Clear();

        var registros = repositorio.Consultar(ahora.AddDays(-1), ahora.AddDays(1), null);

        Assert.HasCount(1, registros);
    }

    private Usuario GuardarUsuario(string dni, string email)
    {
        var docente = new Docente();
        docente.ActualizarDescripcion("Personal docente de la universidad");
        var usuario = new Usuario(dni, "Ana", "Pérez", email, "Clave1234");
        usuario.CambiarTipo(docente);
        contexto.Usuarios.Add(usuario);
        contexto.SaveChanges();
        return usuario;
    }
}
