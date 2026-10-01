using UCD.Dominio.Equipamiento;
using UCD.Dominio.Excepciones;
using UCD.Dominio.Historial;
using UCD.Dominio.Usuarios;

namespace UCD.Dominio.Tests.Historial;

[TestClass]
public class MovimientoDeUnidadTest
{
    private readonly DateTime fechaHoraValida = new(2026, 10, 1, 10, 30, 0);
    private const TipoMovimiento TipoValido = TipoMovimiento.Prestamo;

    private Usuario solicitante = null!;
    private Usuario resolutor = null!;
    private UnidadFisica unidad = null!;

    [TestInitialize]
    public void Inicializar()
    {
        solicitante = new Usuario("12345672", "Juan", "Pérez", "juan@ucd.edu.uy", "Clave1234");
        resolutor = new Usuario("23456783", "Ana", "Gómez", "ana@ucd.edu.uy", "Clave1234");
        unidad = new UnidadFisica("EQP-0042", "Depósito Central", "SN-123456");
    }

    private MovimientoDeUnidad CrearMovimientoValido()
    {
        return new MovimientoDeUnidad(fechaHoraValida, TipoValido, solicitante, resolutor, unidad);
    }

    [TestMethod]
    public void Constructor_DatosValidos_AsignaFechaHora()
    {
        var movimiento = CrearMovimientoValido();

        Assert.AreEqual(fechaHoraValida, movimiento.FechaHora);
    }

    [TestMethod]
    public void Constructor_DatosValidos_AsignaTipo()
    {
        var movimiento = CrearMovimientoValido();

        Assert.AreEqual(TipoValido, movimiento.Tipo);
    }

    [TestMethod]
    public void Constructor_DatosValidos_AsignaSolicitante()
    {
        var movimiento = CrearMovimientoValido();

        Assert.AreSame(solicitante, movimiento.Solicitante);
    }

    [TestMethod]
    public void Constructor_DatosValidos_AsignaUnidad()
    {
        var movimiento = CrearMovimientoValido();

        Assert.AreSame(unidad, movimiento.Unidad);
    }

    [TestMethod]
    public void Constructor_ConResolutor_AsignaResolutor()
    {
        var movimiento = CrearMovimientoValido();

        Assert.AreSame(resolutor, movimiento.Resolutor);
    }

    [TestMethod]
    public void Constructor_SinResolutor_ResolutorEsNulo()
    {
        var movimiento = new MovimientoDeUnidad(fechaHoraValida, TipoValido, solicitante, null, unidad);

        Assert.IsNull(movimiento.Resolutor);
    }

    [TestMethod]
    public void Constructor_SolicitanteNulo_LanzaMovimientoInvalidoExcepcion()
    {
        Usuario solicitanteNulo = null!;

        Assert.ThrowsExactly<MovimientoInvalidoExcepcion>(
            () => new MovimientoDeUnidad(fechaHoraValida, TipoValido, solicitanteNulo, resolutor, unidad));
    }

    [TestMethod]
    public void Constructor_UnidadNula_LanzaMovimientoInvalidoExcepcion()
    {
        UnidadFisica unidadNula = null!;

        Assert.ThrowsExactly<MovimientoInvalidoExcepcion>(
            () => new MovimientoDeUnidad(fechaHoraValida, TipoValido, solicitante, resolutor, unidadNula));
    }
}
