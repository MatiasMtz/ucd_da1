using UCD.Dominio.Devoluciones;
using UCD.Dominio.Equipamiento;
using UCD.Dominio.Excepciones;
using UCD.Dominio.Prestamos;
using UCD.Dominio.Usuarios;
using UCD.Dominio.Usuarios.Tipos;

namespace UCD.Dominio.Tests.Devoluciones;

[TestClass]
public class DevolucionTest
{
    private const string UbicacionValida = "Depósito Central";
    private const string ObservacionDañada = "La pantalla está rota";

    private Usuario funcionario = null!;
    private Prestamo prestamo = null!;
    private UnidadFisica primeraUnidad = null!;
    private UnidadFisica segundaUnidad = null!;
    private DateTime fechaInicio;

    [TestInitialize]
    public void Inicializar()
    {
        var solicitante = new Usuario("12345672", "Juan", "Pérez", "juan@ucd.edu.uy", "Clave1234");
        solicitante.CambiarTipo(new Docente());
        funcionario = new Usuario("30000004", "Ana", "Gómez", "ana@ucd.edu.uy", "Clave1234");
        funcionario.CambiarTipo(new FuncionarioCentroEquipamiento());

        var tipo = new TipoEquipamiento { Nombre = "Notebook", DuracionMaximaDias = 5, Categoria = Categoria.Computacion };
        primeraUnidad = new UnidadFisica("NTB-0001", UbicacionValida, null);
        segundaUnidad = new UnidadFisica("NTB-0002", UbicacionValida, null);
        tipo.AgregarUnidadFisica(primeraUnidad);
        tipo.AgregarUnidadFisica(segundaUnidad);

        fechaInicio = new DateTime(2026, 10, 5, 10, 0, 0);
        prestamo = new Prestamo(solicitante, tipo, 2, fechaInicio, new CalculadoraDiasHabiles([]));
        prestamo.AsignarUnidades([primeraUnidad, segundaUnidad]);
    }

    private List<DetalleDevolucion> DetallesSinObservaciones()
    {
        return
        [
            new DetalleDevolucion(primeraUnidad, new CondicionSinObservaciones(), null),
            new DetalleDevolucion(segundaUnidad, new CondicionSinObservaciones(), null)
        ];
    }

    private Devolucion RegistrarDevolucion(DateTime fechaHora, IReadOnlyList<DetalleDevolucion> detalles)
    {
        return new Devolucion(prestamo, funcionario, fechaHora, detalles);
    }

    [TestMethod]
    public void Constructor_DatosValidos_ElPrestamoQuedaDevuelto()
    {
        RegistrarDevolucion(fechaInicio.AddDays(2), DetallesSinObservaciones());

        Assert.AreEqual(EstadoPrestamo.Devuelto, prestamo.Estado);
    }

    [TestMethod]
    public void Constructor_DatosValidos_RegistraQuienLaRegistra()
    {
        var devolucion = RegistrarDevolucion(fechaInicio.AddDays(2), DetallesSinObservaciones());

        Assert.AreSame(funcionario, devolucion.Registrador);
    }

    [TestMethod]
    public void Constructor_UnidadDañada_QuedaEnMantenimiento()
    {
        List<DetalleDevolucion> detalles =
        [
            new DetalleDevolucion(primeraUnidad, new CondicionDañada(), ObservacionDañada),
            new DetalleDevolucion(segundaUnidad, new CondicionSinObservaciones(), null)
        ];

        RegistrarDevolucion(fechaInicio.AddDays(2), detalles);

        Assert.AreEqual(EstadoUnidadFisica.EnMantenimiento, primeraUnidad.Estado);
    }

    [TestMethod]
    public void Constructor_PrestamoNulo_LanzaPrestamoNuloExcepcion()
    {
        Prestamo prestamoNulo = null!;

        Assert.ThrowsExactly<PrestamoNuloExcepcion>(
            () => new Devolucion(prestamoNulo, funcionario, fechaInicio.AddDays(2), DetallesSinObservaciones()));
    }

    [TestMethod]
    public void Constructor_RegistradorNulo_LanzaRegistradorNuloExcepcion()
    {
        Usuario registradorNulo = null!;

        Assert.ThrowsExactly<RegistradorNuloExcepcion>(
            () => new Devolucion(prestamo, registradorNulo, fechaInicio.AddDays(2), DetallesSinObservaciones()));
    }

    [TestMethod]
    public void Constructor_RegistradorSinPermiso_LanzaUsuarioNoHabilitadoExcepcion()
    {
        var docente = new Usuario("45678905", "Luis", "Díaz", "luis@ucd.edu.uy", "Clave1234");
        docente.CambiarTipo(new Docente());

        Assert.ThrowsExactly<UsuarioNoHabilitadoExcepcion>(
            () => new Devolucion(prestamo, docente, fechaInicio.AddDays(2), DetallesSinObservaciones()));
    }

    [TestMethod]
    public void Constructor_FechaAnteriorAlInicio_LanzaFechaDevolucionInvalidaExcepcion()
    {
        Assert.ThrowsExactly<FechaDevolucionInvalidaExcepcion>(
            () => RegistrarDevolucion(fechaInicio.AddDays(-1), DetallesSinObservaciones()));
    }

    [TestMethod]
    public void Constructor_FechaPosteriorALaEsperada_SeRegistraIgual()
    {
        var devolucion = RegistrarDevolucion(prestamo.FechaEsperadaDevolucion.AddDays(3), DetallesSinObservaciones());

        Assert.AreEqual(prestamo.FechaEsperadaDevolucion.AddDays(3), devolucion.FechaHora);
    }

    [TestMethod]
    public void Constructor_PrestamoNoActivo_LanzaCambioDeEstadoInvalidoExcepcion()
    {
        RegistrarDevolucion(fechaInicio.AddDays(2), DetallesSinObservaciones());

        Assert.ThrowsExactly<CambioDeEstadoInvalidoExcepcion>(
            () => RegistrarDevolucion(fechaInicio.AddDays(3), DetallesSinObservaciones()));
    }

    [TestMethod]
    public void Constructor_FaltaUnaUnidad_LanzaUnidadesDevueltasInvalidasExcepcion()
    {
        List<DetalleDevolucion> detalles = [new DetalleDevolucion(primeraUnidad, new CondicionSinObservaciones(), null)];

        Assert.ThrowsExactly<UnidadesDevueltasInvalidasExcepcion>(
            () => RegistrarDevolucion(fechaInicio.AddDays(2), detalles));
    }

    [TestMethod]
    public void Constructor_UnidadAjenaAlPrestamo_LanzaUnidadesDevueltasInvalidasExcepcion()
    {
        var unidadAjena = new UnidadFisica("NTB-0099", UbicacionValida, null);
        unidadAjena.Prestar();
        List<DetalleDevolucion> detalles =
        [
            new DetalleDevolucion(primeraUnidad, new CondicionSinObservaciones(), null),
            new DetalleDevolucion(unidadAjena, new CondicionSinObservaciones(), null)
        ];

        Assert.ThrowsExactly<UnidadesDevueltasInvalidasExcepcion>(
            () => RegistrarDevolucion(fechaInicio.AddDays(2), detalles));
    }

    [TestMethod]
    public void Constructor_FechaInvalida_NoCambiaElEstadoDelPrestamo()
    {
        Assert.ThrowsExactly<FechaDevolucionInvalidaExcepcion>(
            () => RegistrarDevolucion(fechaInicio.AddDays(-1), DetallesSinObservaciones()));

        Assert.AreEqual(EstadoPrestamo.Activo, prestamo.Estado);
    }

    [TestMethod]
    public void Constructor_DetallesNulos_LanzaUnidadesDevueltasInvalidasExcepcion()
    {
        IReadOnlyList<DetalleDevolucion> detallesNulos = null!;

        Assert.ThrowsExactly<UnidadesDevueltasInvalidasExcepcion>(
            () => RegistrarDevolucion(fechaInicio.AddDays(2), detallesNulos));
    }

    [TestMethod]
    public void Constructor_UnidadRepetida_LanzaUnidadesDevueltasInvalidasExcepcion()
    {
        List<DetalleDevolucion> detalles =
        [
            new DetalleDevolucion(primeraUnidad, new CondicionSinObservaciones(), null),
            new DetalleDevolucion(primeraUnidad, new CondicionSinObservaciones(), null)
        ];

        Assert.ThrowsExactly<UnidadesDevueltasInvalidasExcepcion>(
            () => RegistrarDevolucion(fechaInicio.AddDays(2), detalles));
    }
}
