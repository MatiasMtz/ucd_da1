using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using UCD.Dominio.Equipamiento;

namespace UCD.Persistencia.Tests.Equipamiento;

[TestClass]
public class UnidadFisicaConfiguracionTest
{
    private const int LargoIdentificacion = 8;
    private const int LargoMaximoUbicacion = 80;
    private const int LargoMaximoNumeroSerie = 50;
    private const int LargoMaximoObservaciones = 300;

    private static IReadOnlyIndex? BuscarIndiceDe(string nombrePropiedad)
    {
        using var contexto = ContextoEnMemoria.Crear();
        var unidad = contexto.Model.FindEntityType(typeof(UnidadFisica))!;
        var propiedad = unidad.FindProperty(nombrePropiedad)!;

        return unidad.FindIndex(propiedad);
    }

    [TestMethod]
    public void Identificacion_EnElModelo_EsUnica()
    {
        var indice = BuscarIndiceDe(nameof(UnidadFisica.Identificacion));

        Assert.IsNotNull(indice);
        Assert.IsTrue(indice.IsUnique);
    }

    [TestMethod]
    public void NumeroSerie_EnElModelo_EsUnico()
    {
        var indice = BuscarIndiceDe(nameof(UnidadFisica.NumeroSerie));

        Assert.IsNotNull(indice);
        Assert.IsTrue(indice.IsUnique);
    }

    [TestMethod]
    public void Textos_EnElModelo_TienenLosLargosMaximosDelDominio()
    {
        using var contexto = ContextoEnMemoria.Crear();
        var unidad = contexto.Model.FindEntityType(typeof(UnidadFisica))!;

        Assert.AreEqual(LargoIdentificacion, unidad.FindProperty(nameof(UnidadFisica.Identificacion))!.GetMaxLength());
        Assert.AreEqual(LargoMaximoUbicacion, unidad.FindProperty(nameof(UnidadFisica.Ubicacion))!.GetMaxLength());
        Assert.AreEqual(LargoMaximoNumeroSerie, unidad.FindProperty(nameof(UnidadFisica.NumeroSerie))!.GetMaxLength());
        Assert.AreEqual(LargoMaximoObservaciones, unidad.FindProperty(nameof(UnidadFisica.Observaciones))!.GetMaxLength());
    }
}
