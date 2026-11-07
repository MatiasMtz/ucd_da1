using UCD.Dominio.Equipamiento;

namespace UCD.Persistencia.Tests.Equipamiento;

[TestClass]
public class UnidadFisicaConfiguracionTest
{
    [TestMethod]
    public void Identificacion_EnElModelo_EsUnica()
    {
        using var contexto = ContextoEnMemoria.Crear();
        var unidad = contexto.Model.FindEntityType(typeof(UnidadFisica))!;
        var identificacion = unidad.FindProperty(nameof(UnidadFisica.Identificacion))!;

        var indice = unidad.FindIndex(identificacion);

        Assert.IsNotNull(indice);
        Assert.IsTrue(indice.IsUnique);
    }

    [TestMethod]
    public void NumeroSerie_EnElModelo_EsUnico()
    {
        using var contexto = ContextoEnMemoria.Crear();
        var unidad = contexto.Model.FindEntityType(typeof(UnidadFisica))!;
        var numeroSerie = unidad.FindProperty(nameof(UnidadFisica.NumeroSerie))!;

        var indice = unidad.FindIndex(numeroSerie);

        Assert.IsNotNull(indice);
        Assert.IsTrue(indice.IsUnique);
    }
}
