using UCD.Dominio.Devoluciones;
using UCD.Dominio.Equipamiento;

namespace UCD.Dominio.Tests.Devoluciones;

[TestClass]
public class DetalleDevolucionTest
{
    private UnidadFisica unidad = null!;
    private CondicionDevolucion condicion = null!;

    [TestInitialize]
    public void Inicializar()
    {
        unidad = new UnidadFisica("EQP-0042", "Depósito Central", "SN-123456");
        unidad.Prestar();
        condicion = new CondicionSinObservaciones();
    }

    private DetalleDevolucion CrearDetalleDevolucionValido()
    {
        return new DetalleDevolucion(unidad, condicion, null);
    }

    [TestMethod]
    public void Constructor_DatosValidos_AsignaUnidad()
    {
        var detalle = CrearDetalleDevolucionValido();

        Assert.AreSame(unidad, detalle.Unidad);
    }

    [TestMethod]
    public void Constructor_DatosValidos_AsignaCondicion()
    {
        var detalle = CrearDetalleDevolucionValido();

        Assert.AreSame(condicion, detalle.Condicion);
    }
}
