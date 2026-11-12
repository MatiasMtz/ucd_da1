using UCD.Dominio.Equipamiento;
using UCD.Dominio.Historial;
using UCD.Dominio.Prestamos;
using UCD.Dominio.Usuarios;
using UCD.Dominio.Usuarios.Tipos;
using UCD.Persistencia.Historial;

namespace UCD.Persistencia.Tests.Historial;

[TestClass]
public class RepositorioMovimientosBaseDeDatosTest
{
    private const string DescripcionDocente = "Docente de la universidad";
    private const string DescripcionSupervisor = "Supervisor del centro de equipamiento";
    private const string DniSolicitante = "12345672";
    private const string DniResolutor = "23456783";
    private const string IdentificacionUnidad = "EQP-0001";

    private readonly DateTime fechaHora = new(2026, 10, 5, 10, 0, 0);
    private Catalogo catalogo = null!;

    private ContextoUCD contexto = null!;
    private RepositorioMovimientosBaseDeDatos repositorio = null!;
    private Usuario solicitante = null!;
    private TipoEquipamiento tipoEquipamiento = null!;
    private UnidadFisica unidad = null!;

    [TestInitialize]
    public void Inicializar()
    {
        contexto = ContextoEnMemoria.Crear();
        repositorio = new RepositorioMovimientosBaseDeDatos(contexto);

        var docente = new Docente();
        docente.ActualizarDescripcion(DescripcionDocente);
        solicitante = new Usuario(DniSolicitante, "Juan", "Pérez", "juan@ucd.edu.uy", "Clave1234");
        solicitante.CambiarTipo(docente);

        catalogo = new Catalogo { Nombre = "Electrónica" };
        tipoEquipamiento = CrearTipoEn(catalogo);
        unidad = new UnidadFisica(IdentificacionUnidad, "Depósito central", null);
        tipoEquipamiento.AgregarUnidadFisica(unidad);
    }

    [TestCleanup]
    public void Limpiar()
    {
        contexto.Dispose();
    }

    private static TipoEquipamiento CrearTipoEn(Catalogo catalogoDelTipo)
    {
        var tipo = new TipoEquipamiento
        {
            Nombre = "Notebook",
            DuracionMaximaDias = 5,
            Categoria = Categoria.Computacion
        };
        catalogoDelTipo.AgregarTipoEquipamiento(tipo);
        return tipo;
    }

    private Prestamo CrearPrestamoDe(TipoEquipamiento tipo)
    {
        return new Prestamo(solicitante, tipo, 1, fechaHora, new CalculadoraDiasHabiles([]));
    }

    private Usuario CrearResolutor()
    {
        var supervisor = new Supervisor();
        supervisor.ActualizarDescripcion(DescripcionSupervisor);
        var resolutor = new Usuario(DniResolutor, "Ana", "Gómez", "ana@ucd.edu.uy", "Clave1234");
        resolutor.CambiarTipo(supervisor);
        return resolutor;
    }

    [TestMethod]
    public void Agregar_MovimientoSolicitud_SeGuardaConSuFechaHora()
    {
        var movimiento = new MovimientoSolicitud(fechaHora, CrearPrestamoDe(tipoEquipamiento));

        repositorio.Agregar(movimiento);
        contexto.ChangeTracker.Clear();

        Assert.AreEqual(fechaHora, contexto.Movimientos.Single().FechaHora);
    }

    [TestMethod]
    public void Agregar_MovimientoDeUnPrestamoGuardadoNoTrackeado_NoVuelveAGuardarElPrestamo()
    {
        Prestamo prestamo = CrearPrestamoDe(tipoEquipamiento);
        contexto.Prestamos.Add(prestamo);
        contexto.SaveChanges();
        contexto.ChangeTracker.Clear();

        repositorio.Agregar(new MovimientoSolicitud(fechaHora, prestamo));
        contexto.ChangeTracker.Clear();

        Assert.AreEqual(1, contexto.Prestamos.Count());
    }

    [TestMethod]
    public void ObtenerTodos_DosMovimientos_DevuelveAmbos()
    {
        var prestamo = CrearPrestamoDe(tipoEquipamiento);
        repositorio.Agregar(new MovimientoSolicitud(fechaHora, prestamo));
        repositorio.Agregar(new MovimientoRechazo(fechaHora.AddHours(1), prestamo, null));
        contexto.ChangeTracker.Clear();

        var movimientos = repositorio.ObtenerTodos();

        Assert.HasCount(2, movimientos);
    }

    [TestMethod]
    public void ObtenerTodos_Movimiento_SeRecuperaConSuSolicitante()
    {
        repositorio.Agregar(new MovimientoSolicitud(fechaHora, CrearPrestamoDe(tipoEquipamiento)));
        contexto.ChangeTracker.Clear();

        Movimiento movimiento = repositorio.ObtenerTodos().Single();

        Assert.AreEqual(DniSolicitante, movimiento.Solicitante.Dni);
    }

    [TestMethod]
    public void ObtenerTodos_DosMovimientos_DevuelveElMasRecientePrimero()
    {
        Prestamo prestamo = CrearPrestamoDe(tipoEquipamiento);
        repositorio.Agregar(new MovimientoSolicitud(fechaHora, prestamo));
        repositorio.Agregar(new MovimientoRechazo(fechaHora.AddHours(1), prestamo, null));
        contexto.ChangeTracker.Clear();

        IReadOnlyList<Movimiento> movimientos = repositorio.ObtenerTodos();

        Assert.AreEqual(fechaHora.AddHours(1), movimientos.First().FechaHora);
    }

    [TestMethod]
    public void ObtenerDelCatalogo_MovimientoDeOtroCatalogo_NoLoDevuelve()
    {
        var otroCatalogo = new Catalogo { Nombre = "Audiovisuales" };
        repositorio.Agregar(new MovimientoSolicitud(fechaHora, CrearPrestamoDe(tipoEquipamiento)));
        repositorio.Agregar(new MovimientoSolicitud(fechaHora.AddHours(1), CrearPrestamoDe(CrearTipoEn(otroCatalogo))));
        contexto.ChangeTracker.Clear();

        var movimientos = repositorio.ObtenerDelCatalogo(catalogo);

        var fechasEsperadas = new List<DateTime> { fechaHora };
        CollectionAssert.AreEqual(fechasEsperadas, movimientos.Select(movimiento => movimiento.FechaHora).ToList());
    }

    [TestMethod]
    public void ObtenerDelCatalogo_Movimiento_SeRecuperaConSuSolicitante()
    {
        repositorio.Agregar(new MovimientoSolicitud(fechaHora, CrearPrestamoDe(tipoEquipamiento)));
        contexto.ChangeTracker.Clear();

        var movimiento = repositorio.ObtenerDelCatalogo(catalogo).Single();

        Assert.AreEqual(DniSolicitante, movimiento.Solicitante.Dni);
    }

    [TestMethod]
    public void ObtenerDelCatalogo_MovimientoDeUnidad_SeRecuperaConSuUnidad()
    {
        repositorio.Agregar(new MovimientoPrestamo(fechaHora, CrearPrestamoDe(tipoEquipamiento), null, unidad));
        contexto.ChangeTracker.Clear();

        var movimiento = (MovimientoDeUnidad)repositorio.ObtenerDelCatalogo(catalogo).Single();

        Assert.AreEqual(IdentificacionUnidad, movimiento.Unidad.Identificacion);
    }

    [TestMethod]
    public void ObtenerDelCatalogo_MovimientoAprobacion_SeRecuperaConSuResolutor()
    {
        repositorio.Agregar(new MovimientoAprobacion(fechaHora, CrearPrestamoDe(tipoEquipamiento), CrearResolutor()));
        contexto.ChangeTracker.Clear();

        var movimiento = repositorio.ObtenerDelCatalogo(catalogo).Single();

        Assert.AreEqual(DniResolutor, movimiento.Resolutor?.Dni);
    }

    [TestMethod]
    public void ObtenerDelCatalogo_DosMovimientos_DevuelveElMasRecientePrimero()
    {
        var prestamo = CrearPrestamoDe(tipoEquipamiento);
        repositorio.Agregar(new MovimientoSolicitud(fechaHora, prestamo));
        repositorio.Agregar(new MovimientoRechazo(fechaHora.AddHours(1), prestamo, null));
        contexto.ChangeTracker.Clear();

        var movimientos = repositorio.ObtenerDelCatalogo(catalogo);

        Assert.AreEqual(fechaHora.AddHours(1), movimientos.First().FechaHora);
    }

    [TestMethod]
    public void ObtenerEntre_MovimientosAntesDentroYDespues_DevuelveSoloElDelRango()
    {
        var prestamo = CrearPrestamoDe(tipoEquipamiento);
        repositorio.Agregar(new MovimientoSolicitud(fechaHora.AddDays(-1), prestamo));
        repositorio.Agregar(new MovimientoRechazo(fechaHora, prestamo, null));
        repositorio.Agregar(new MovimientoSolicitud(fechaHora.AddDays(2), CrearPrestamoDe(tipoEquipamiento)));
        contexto.ChangeTracker.Clear();

        var movimientos = repositorio.ObtenerEntre(fechaHora, fechaHora.AddDays(1));

        var fechasEsperadas = new List<DateTime> { fechaHora };
        CollectionAssert.AreEqual(fechasEsperadas, movimientos.Select(movimiento => movimiento.FechaHora).ToList());
    }

    [TestMethod]
    public void ObtenerEntre_MovimientoMasTardeElUltimoDia_LoDevuelve()
    {
        var ultimoDia = new DateTime(2026, 10, 6);
        repositorio.Agregar(new MovimientoSolicitud(ultimoDia.AddHours(18), CrearPrestamoDe(tipoEquipamiento)));
        contexto.ChangeTracker.Clear();

        var movimientos = repositorio.ObtenerEntre(fechaHora, ultimoDia);

        Assert.HasCount(1, movimientos);
    }

    [TestMethod]
    public void ObtenerEntre_Movimiento_SeRecuperaConSuCatalogo()
    {
        repositorio.Agregar(new MovimientoSolicitud(fechaHora, CrearPrestamoDe(tipoEquipamiento)));
        contexto.ChangeTracker.Clear();

        var movimiento = repositorio.ObtenerEntre(fechaHora, fechaHora).Single();

        Assert.AreEqual(catalogo.Nombre, movimiento.Catalogo?.Nombre);
    }

    [TestMethod]
    public void ObtenerSolicitudesEntre_SolicitudesAntesDentroYDespues_DevuelveSoloLaDelRango()
    {
        repositorio.Agregar(new MovimientoSolicitud(fechaHora.AddDays(-1), CrearPrestamoDe(tipoEquipamiento)));
        repositorio.Agregar(new MovimientoSolicitud(fechaHora.AddDays(1).AddHours(8), CrearPrestamoDe(tipoEquipamiento)));
        repositorio.Agregar(new MovimientoSolicitud(fechaHora.AddDays(2), CrearPrestamoDe(tipoEquipamiento)));
        contexto.ChangeTracker.Clear();

        var solicitudes = repositorio.ObtenerSolicitudesEntre(fechaHora, fechaHora.AddDays(1));

        var fechasEsperadas = new List<DateTime> { fechaHora.AddDays(1).AddHours(8) };
        CollectionAssert.AreEqual(fechasEsperadas, solicitudes.Select(solicitud => solicitud.FechaHora).ToList());
    }

    [TestMethod]
    public void ObtenerSolicitudesEntre_Solicitud_SeRecuperaConSolicitanteYCatalogo()
    {
        repositorio.Agregar(new MovimientoSolicitud(fechaHora, CrearPrestamoDe(tipoEquipamiento)));
        contexto.ChangeTracker.Clear();

        var solicitud = repositorio.ObtenerSolicitudesEntre(fechaHora, fechaHora).Single();

        Assert.AreEqual(DniSolicitante, solicitud.Solicitante.Dni);
        Assert.AreEqual(catalogo.Nombre, solicitud.Catalogo?.Nombre);
    }

    [TestMethod]
    public void ObtenerSolicitudesEntre_PrestamoRechazado_SeRecuperaConSuResolutor()
    {
        var prestamo = CrearPrestamoDe(tipoEquipamiento);
        prestamo.Rechazar(CrearResolutor(), "No hay unidades disponibles");
        repositorio.Agregar(new MovimientoSolicitud(fechaHora, prestamo));
        contexto.ChangeTracker.Clear();

        var solicitud = repositorio.ObtenerSolicitudesEntre(fechaHora, fechaHora).Single();

        Assert.AreEqual(DniResolutor, solicitud.Prestamo.Resolutor?.Dni);
    }

    [TestMethod]
    public void ObtenerSolicitudesEntre_PrestamoActivo_SeRecuperaConSusUnidades()
    {
        var prestamo = CrearPrestamoDe(tipoEquipamiento);
        prestamo.AsignarUnidades([unidad]);
        repositorio.Agregar(new MovimientoSolicitud(fechaHora, prestamo));
        contexto.ChangeTracker.Clear();

        var solicitud = repositorio.ObtenerSolicitudesEntre(fechaHora, fechaHora).Single();

        Assert.AreEqual(IdentificacionUnidad, solicitud.Prestamo.UnidadesAsignadas.Single().Identificacion);
    }
}
