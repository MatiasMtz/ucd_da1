using UCD.Dominio.Entidades;

namespace UCD.Dominio.Tests;

[TestClass]
public class UnidadFisicaTest
{
    private const string IdentificacionValida = "EQP-0042";
    private const string UbicacionValida = "Depósito Central";
    private const string NumeroSerieValido = "SN-123456";

    [TestMethod]
    public void Constructor_DatosValidos_AsignaIdentificacion()
    {
        var unidad = new UnidadFisica(IdentificacionValida, UbicacionValida, NumeroSerieValido);

        Assert.AreEqual(IdentificacionValida, unidad.Identificacion);
    }

    [TestMethod]
    public void Constructor_DatosValidos_AsignaUbicacion()
    {
        var unidad = new UnidadFisica(IdentificacionValida, UbicacionValida, NumeroSerieValido);

        Assert.AreEqual(UbicacionValida, unidad.Ubicacion);
    }

    [TestMethod]
    public void Constructor_DatosValidos_AsignaNumeroSerie()
    {
        var unidad = new UnidadFisica(IdentificacionValida, UbicacionValida, NumeroSerieValido);

        Assert.AreEqual(NumeroSerieValido, unidad.NumeroSerie);
    }

    [TestMethod]
    public void Constructor_SinNumeroSerie_NumeroSerieEsNulo()
    {
        var unidad = new UnidadFisica(IdentificacionValida, UbicacionValida, null);

        Assert.IsNull(unidad.NumeroSerie);
    }
}
