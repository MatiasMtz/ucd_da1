using UCD.Dominio.Excepciones;
using UCD.Dominio.Historial;
using UCD.Dominio.Usuarios;

namespace UCD.Dominio.Tests.Historial;

[TestClass]
public class MovimientoRechazoTest
{
    private readonly DateTime fechaHoraValida = new(2026, 10, 1, 10, 30, 0);

    private Usuario solicitante = null!;
    private Usuario resolutor = null!;

    [TestInitialize]
    public void Inicializar()
    {
        solicitante = new Usuario("12345672", "Juan", "Pérez", "juan@ucd.edu.uy", "Clave1234");
        resolutor = new Usuario("23456783", "Ana", "Gómez", "ana@ucd.edu.uy", "Clave1234");
    }

    private MovimientoRechazo CrearMovimientoRechazoValido()
    {
        return new MovimientoRechazo(fechaHoraValida, solicitante, resolutor);
    }

    [TestMethod]
    public void Constructor_DatosValidos_TipoEsRechazo()
    {
        var movimiento = CrearMovimientoRechazoValido();

        Assert.AreEqual(TipoMovimiento.Rechazo, movimiento.Tipo);
    }

    [TestMethod]
    public void Constructor_ResolutorNulo_LanzaResolutorNuloExcepcion()
    {
        Usuario resolutorNulo = null!;

        Assert.ThrowsExactly<ResolutorNuloExcepcion>(
            () => new MovimientoRechazo(fechaHoraValida, solicitante, resolutorNulo));
    }

    [TestMethod]
    public void Constructor_DatosValidos_AsignaResolutor()
    {
        var movimiento = CrearMovimientoRechazoValido();

        Assert.AreSame(resolutor, movimiento.Resolutor);
    }
}
