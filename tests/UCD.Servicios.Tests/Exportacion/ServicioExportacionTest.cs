using UCD.Dominio.Usuarios;
using UCD.Dominio.Usuarios.Tipos;
using UCD.Servicios.Excepciones;
using UCD.Servicios.Exportacion;
using UCD.Servicios.Tests.Fakes;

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

    [TestInitialize]
    public void Inicializar()
    {
        repositorioMovimientos = new RepositorioMovimientosFake();
        repositorioDevoluciones = new RepositorioDevolucionesFake();
        generadorCsv = new GeneradorArchivosFake("Préstamos.csv");
        generadorXlsx = new GeneradorArchivosFake("Histórico.xlsx");
        servicio = new ServicioExportacion(repositorioMovimientos, repositorioDevoluciones, [generadorCsv, generadorXlsx]);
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
}
