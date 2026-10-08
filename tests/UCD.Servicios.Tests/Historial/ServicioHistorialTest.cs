using UCD.Dominio.Historial;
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

    private RepositorioMovimientosFake repositorioMovimientos = null!;
    private ServicioHistorial servicioHistorial = null!;
    private Usuario solicitante = null!;

    [TestInitialize]
    public void Inicializar()
    {
        repositorioMovimientos = new RepositorioMovimientosFake();
        servicioHistorial = new ServicioHistorial(repositorioMovimientos);
        solicitante = new Usuario("12345672", "Juan", "Pérez", "juan@ucd.edu.uy", "Clave1234");
    }

    private Usuario CrearUsuarioDeTipo(TipoUsuario tipo)
    {
        var usuario = new Usuario("30000004", "Ana", "Gómez", "ana@ucd.edu.uy", "Clave1234");
        usuario.CambiarTipo(tipo);
        return usuario;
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
        var movimiento = new MovimientoSolicitud(fechaHoraValida, solicitante);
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
        var anterior = new MovimientoSolicitud(fechaHoraValida, solicitante);
        var posterior = new MovimientoSolicitud(fechaHoraValida.AddDays(1), solicitante);
        repositorioMovimientos.Agregar(anterior);
        repositorioMovimientos.Agregar(posterior);

        IReadOnlyList<Movimiento> movimientos = servicioHistorial.Consultar(CrearUsuarioDeTipo(new Supervisor()));

        Assert.AreSame(posterior, movimientos[0]);
    }

    [TestMethod]
    public void Consultar_Administrador_DevuelveLosMovimientos()
    {
        repositorioMovimientos.Agregar(new MovimientoSolicitud(fechaHoraValida, solicitante));

        IReadOnlyList<Movimiento> movimientos = servicioHistorial.Consultar(CrearUsuarioDeTipo(new Administrador()));

        Assert.HasCount(1, movimientos);
    }
}
