using UCD.Dominio.Historial;
using UCD.Dominio.Usuarios;
using UCD.Persistencia.Historial;

namespace UCD.Persistencia.Tests.Historial;

[TestClass]
public class RepositorioMovimientosEnMemoriaTest
{
    private readonly DateTime fechaHoraValida = new(2026, 10, 5, 10, 0, 0);

    private RepositorioMovimientosEnMemoria repositorio = null!;
    private Usuario solicitante = null!;

    [TestInitialize]
    public void Inicializar()
    {
        repositorio = new RepositorioMovimientosEnMemoria();
        solicitante = new Usuario("12345672", "Juan", "Pérez", "juan@ucd.edu.uy", "Clave1234");
    }

    [TestMethod]
    public void ObtenerTodos_RepositorioVacio_DevuelveListaVacia()
    {
        Assert.IsEmpty(repositorio.ObtenerTodos());
    }

    [TestMethod]
    public void Agregar_MovimientoValido_SeObtieneEnTodos()
    {
        var movimiento = new MovimientoSolicitud(fechaHoraValida, solicitante);

        repositorio.Agregar(movimiento);

        Assert.Contains(movimiento, repositorio.ObtenerTodos());
    }

    [TestMethod]
    public void ObtenerTodos_MovimientosAgregados_NoSePuedenModificar()
    {
        repositorio.Agregar(new MovimientoSolicitud(fechaHoraValida, solicitante));

        var movimientos = (ICollection<Movimiento>)repositorio.ObtenerTodos();

        Assert.IsTrue(movimientos.IsReadOnly);
    }

    [TestMethod]
    public void Agregar_DosMovimientos_ConservaAmbos()
    {
        repositorio.Agregar(new MovimientoSolicitud(fechaHoraValida, solicitante));
        repositorio.Agregar(new MovimientoSolicitud(fechaHoraValida.AddHours(1), solicitante));

        Assert.HasCount(2, repositorio.ObtenerTodos());
    }
}
