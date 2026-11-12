using UCD.Dominio.Equipamiento;
using UCD.Dominio.Historial;
using UCD.Dominio.Prestamos;
using UCD.Dominio.Usuarios;
using UCD.Dominio.Usuarios.Tipos;
using UCD.Persistencia.Historial;

namespace UCD.Persistencia.Tests.Historial;

[TestClass]
public class RepositorioMovimientosEnMemoriaTest
{
    private readonly DateTime fechaHoraValida = new(2026, 10, 5, 10, 0, 0);

    private RepositorioMovimientosEnMemoria repositorio = null!;
    private Prestamo prestamo = null!;

    [TestInitialize]
    public void Inicializar()
    {
        repositorio = new RepositorioMovimientosEnMemoria();
        prestamo = new PrestamoDePrueba().Crear();
    }

    private static Prestamo CrearPrestamoEn(Catalogo catalogo)
    {
        var solicitante = new Usuario("12345672", "Juan", "Pérez", "juan@ucd.edu.uy", "Clave1234");
        solicitante.CambiarTipo(new Estudiante());
        var tipo = new TipoEquipamiento
        {
            Nombre = "Notebook",
            DuracionMaximaDias = 5,
            Categoria = Categoria.Computacion
        };
        catalogo.AgregarTipoEquipamiento(tipo);
        return new Prestamo(solicitante, tipo, 1, new DateTime(2026, 10, 1), new CalculadoraDiasHabiles([]));
    }

    [TestMethod]
    public void ObtenerTodos_RepositorioVacio_DevuelveListaVacia()
    {
        Assert.IsEmpty(repositorio.ObtenerTodos());
    }

    [TestMethod]
    public void Agregar_MovimientoValido_SeObtieneEnTodos()
    {
        var movimiento = new MovimientoSolicitud(fechaHoraValida, prestamo);

        repositorio.Agregar(movimiento);

        Assert.Contains(movimiento, repositorio.ObtenerTodos());
    }

    [TestMethod]
    public void ObtenerTodos_MovimientosAgregados_NoSePuedenModificar()
    {
        repositorio.Agregar(new MovimientoSolicitud(fechaHoraValida, prestamo));

        var movimientos = (ICollection<Movimiento>)repositorio.ObtenerTodos();

        Assert.IsTrue(movimientos.IsReadOnly);
    }

    [TestMethod]
    public void Agregar_DosMovimientos_ConservaAmbos()
    {
        repositorio.Agregar(new MovimientoSolicitud(fechaHoraValida, prestamo));
        repositorio.Agregar(new MovimientoSolicitud(fechaHoraValida.AddHours(1), prestamo));

        Assert.HasCount(2, repositorio.ObtenerTodos());
    }

    [TestMethod]
    public void ObtenerDelCatalogo_MovimientosDeDosCatalogos_DevuelveLosDelCatalogoDelMasRecienteAlMasAntiguo()
    {
        var catalogo = new Catalogo { Nombre = "Electrónica" };
        Prestamo prestamoDelCatalogo = CrearPrestamoEn(catalogo);
        repositorio.Agregar(new MovimientoSolicitud(fechaHoraValida, prestamoDelCatalogo));
        repositorio.Agregar(new MovimientoRechazo(fechaHoraValida.AddHours(1), prestamoDelCatalogo, null));
        repositorio.Agregar(new MovimientoSolicitud(fechaHoraValida.AddHours(2),
            CrearPrestamoEn(new Catalogo { Nombre = "Audiovisuales" })));

        IReadOnlyList<Movimiento> movimientos = repositorio.ObtenerDelCatalogo(catalogo);

        var fechasEsperadas = new List<DateTime> { fechaHoraValida.AddHours(1), fechaHoraValida };
        CollectionAssert.AreEqual(fechasEsperadas, movimientos.Select(movimiento => movimiento.FechaHora).ToList());
    }

    [TestMethod]
    public void ObtenerEntre_MovimientosAntesDentroYDespues_DevuelveLosDelRangoConSusExtremos()
    {
        var ultimoDia = new DateTime(2026, 10, 6);
        repositorio.Agregar(new MovimientoSolicitud(fechaHoraValida.AddDays(-1), prestamo));
        repositorio.Agregar(new MovimientoSolicitud(ultimoDia.AddHours(18), prestamo));
        repositorio.Agregar(new MovimientoSolicitud(ultimoDia.AddDays(1), prestamo));

        IReadOnlyList<Movimiento> movimientos = repositorio.ObtenerEntre(fechaHoraValida, ultimoDia);

        var fechasEsperadas = new List<DateTime> { ultimoDia.AddHours(18) };
        CollectionAssert.AreEqual(fechasEsperadas, movimientos.Select(movimiento => movimiento.FechaHora).ToList());
    }
}
