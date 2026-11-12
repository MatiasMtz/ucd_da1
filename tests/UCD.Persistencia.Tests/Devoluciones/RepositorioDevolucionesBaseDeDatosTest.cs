using UCD.Dominio.Devoluciones;
using UCD.Dominio.Equipamiento;
using UCD.Dominio.Prestamos;
using UCD.Dominio.Usuarios;
using UCD.Dominio.Usuarios.Tipos;
using UCD.Persistencia.Devoluciones;

namespace UCD.Persistencia.Tests.Devoluciones;

[TestClass]
public class RepositorioDevolucionesBaseDeDatosTest
{
    private const string DescripcionDocente = "Docente de la universidad";
    private const string DescripcionFuncionario = "Funcionario del centro de equipamiento";
    private const string IdentificacionUnidad = "EQP-0001";
    private const string Observaciones = "La pantalla tiene un píxel muerto";

    private readonly DateTime fechaInicio = new(2026, 10, 5, 10, 0, 0);

    private ContextoUCD contexto = null!;
    private RepositorioDevolucionesBaseDeDatos repositorio = null!;
    private Usuario funcionario = null!;
    private UnidadFisica unidad = null!;
    private Prestamo prestamo = null!;

    [TestInitialize]
    public void Inicializar()
    {
        contexto = ContextoEnMemoria.Crear();
        repositorio = new RepositorioDevolucionesBaseDeDatos(contexto);

        var docente = new Docente();
        docente.ActualizarDescripcion(DescripcionDocente);
        var solicitante = new Usuario("12345672", "Juan", "Pérez", "juan@ucd.edu.uy", "Clave1234");
        solicitante.CambiarTipo(docente);

        var tipoFuncionario = new FuncionarioCentroEquipamiento();
        tipoFuncionario.ActualizarDescripcion(DescripcionFuncionario);
        funcionario = new Usuario("23456783", "Ana", "Gómez", "ana@ucd.edu.uy", "Clave1234");
        funcionario.CambiarTipo(tipoFuncionario);

        var catalogo = new Catalogo { Nombre = "Electrónica" };
        var tipoEquipamiento = new TipoEquipamiento
        {
            Nombre = "Notebook",
            DuracionMaximaDias = 5,
            Categoria = Categoria.Computacion
        };
        catalogo.AgregarTipoEquipamiento(tipoEquipamiento);
        unidad = new UnidadFisica(IdentificacionUnidad, "Depósito central", null);
        tipoEquipamiento.AgregarUnidadFisica(unidad);

        prestamo = new Prestamo(solicitante, tipoEquipamiento, 1, fechaInicio, new CalculadoraDiasHabiles([]));
        prestamo.AsignarUnidades([unidad]);
    }

    [TestCleanup]
    public void Limpiar()
    {
        contexto.Dispose();
    }

    private Devolucion CrearDevolucion(CondicionDevolucion condicion)
    {
        return new Devolucion(prestamo, funcionario, fechaInicio.AddDays(2),
            [new DetalleDevolucion(unidad, condicion, Observaciones)]);
    }

    [TestMethod]
    public void Agregar_DevolucionValida_SeGuardaEnLaBase()
    {
        repositorio.Agregar(CrearDevolucion(new CondicionSinObservaciones()));
        contexto.ChangeTracker.Clear();

        Assert.AreEqual(1, contexto.Set<Devolucion>().Count());
    }

    [TestMethod]
    public void ObtenerTodas_DevolucionGuardada_LaDevuelveConSuPrestamoYRegistrador()
    {
        repositorio.Agregar(CrearDevolucion(new CondicionSinObservaciones()));
        contexto.ChangeTracker.Clear();

        Devolucion recuperada = repositorio.ObtenerTodas().Single();

        Assert.AreEqual(EstadoPrestamo.Devuelto, recuperada.Prestamo.Estado);
        Assert.AreEqual(funcionario.Dni, recuperada.Registrador.Dni);
    }

    [TestMethod]
    public void ObtenerTodas_DetalleGuardado_LoDevuelveConSuUnidadYObservaciones()
    {
        repositorio.Agregar(CrearDevolucion(new CondicionSinObservaciones()));
        contexto.ChangeTracker.Clear();

        DetalleDevolucion detalle = repositorio.ObtenerTodas().Single().Detalles.Single();

        Assert.AreEqual(IdentificacionUnidad, detalle.Unidad.Identificacion);
        Assert.AreEqual(Observaciones, detalle.Observaciones);
    }

    [TestMethod]
    public void ObtenerTodas_DetalleConFallas_RecuperaLaCondicionConFallas()
    {
        repositorio.Agregar(CrearDevolucion(new CondicionConFallas()));
        contexto.ChangeTracker.Clear();

        DetalleDevolucion detalle = repositorio.ObtenerTodas().Single().Detalles.Single();

        Assert.IsInstanceOfType<CondicionConFallas>(detalle.Condicion);
    }

    [TestMethod]
    public void Agregar_PrestamoGuardadoNoTrackeado_NoLoDuplica()
    {
        contexto.Add(funcionario);
        contexto.Prestamos.Add(prestamo);
        contexto.SaveChanges();
        contexto.ChangeTracker.Clear();

        repositorio.Agregar(CrearDevolucion(new CondicionSinObservaciones()));
        contexto.ChangeTracker.Clear();

        Assert.AreEqual(1, contexto.Prestamos.Count());
    }

    [TestMethod]
    public void Agregar_PrestamoYaTrackeadoPorElContexto_GuardaLaDevolucion()
    {
        contexto.Add(funcionario);
        contexto.Prestamos.Add(prestamo);
        contexto.SaveChanges();
        contexto.ChangeTracker.Clear();
        contexto.Prestamos.Attach(prestamo);

        repositorio.Agregar(CrearDevolucion(new CondicionConFallas()));
        contexto.ChangeTracker.Clear();

        Assert.AreEqual(1, contexto.Devoluciones.Count());
    }

        [TestMethod]
    public void ObtenerEntre_DevolucionElUltimoDiaDelRango_LaDevuelve()
    {
        repositorio.Agregar(CrearDevolucion(new CondicionSinObservaciones()));
        contexto.ChangeTracker.Clear();

        var devoluciones = repositorio.ObtenerEntre(fechaInicio, fechaInicio.AddDays(2).Date);

        Assert.HasCount(1, devoluciones);
    }

    [TestMethod]
    public void ObtenerEntre_DevolucionDespuesDelRango_NoLaDevuelve()
    {
        repositorio.Agregar(CrearDevolucion(new CondicionSinObservaciones()));
        contexto.ChangeTracker.Clear();

        var devoluciones = repositorio.ObtenerEntre(fechaInicio, fechaInicio.AddDays(1));

        Assert.IsEmpty(devoluciones);
    }

    [TestMethod]
    public void ObtenerEntre_Devolucion_SeRecuperaConSolicitanteYCatalogo()
    {
        repositorio.Agregar(CrearDevolucion(new CondicionSinObservaciones()));
        contexto.ChangeTracker.Clear();

        Devolucion devolucion = repositorio.ObtenerEntre(fechaInicio, fechaInicio.AddDays(2)).Single();

        Assert.AreEqual(prestamo.Solicitante.Dni, devolucion.Prestamo.Solicitante.Dni);
        Assert.AreEqual(prestamo.Catalogo?.Nombre, devolucion.Prestamo.Catalogo?.Nombre);
    }

    [TestMethod]
    public void ObtenerEntre_Devolucion_SeRecuperaConSuRegistrador()
    {
        repositorio.Agregar(CrearDevolucion(new CondicionSinObservaciones()));
        contexto.ChangeTracker.Clear();

        Devolucion devolucion = repositorio.ObtenerEntre(fechaInicio, fechaInicio.AddDays(2)).Single();

        Assert.AreEqual(funcionario.Dni, devolucion.Registrador.Dni);
    }

    [TestMethod]
    public void ObtenerEntre_DetalleConFallas_SeRecuperaConSuUnidadYCondicion()
    {
        repositorio.Agregar(CrearDevolucion(new CondicionConFallas()));
        contexto.ChangeTracker.Clear();

        DetalleDevolucion detalle = repositorio.ObtenerEntre(fechaInicio, fechaInicio.AddDays(2)).Single().Detalles.Single();

        Assert.AreEqual(IdentificacionUnidad, detalle.Unidad.Identificacion);
        Assert.IsInstanceOfType<CondicionConFallas>(detalle.Condicion);
    }
}
