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
    [DataRow(nameof(UnidadFisica.Identificacion), UnidadFisica.LargoIdentificacion)]
    [DataRow(nameof(UnidadFisica.Ubicacion), UnidadFisica.LargoMaximoUbicacion)]
    [DataRow(nameof(UnidadFisica.NumeroSerie), UnidadFisica.LargoMaximoNumeroSerie)]
    [DataRow(nameof(UnidadFisica.Observaciones), UnidadFisica.LargoMaximoObservaciones)]
    public void Propiedad_EnElModelo_TieneSuLargoMaximo(string propiedad, int largoMaximo)
    {
        using var contexto = ContextoEnMemoria.Crear();
        var entidad = contexto.Model.FindEntityType(typeof(UnidadFisica))!;

        Assert.AreEqual(largoMaximo, entidad.FindProperty(propiedad)!.GetMaxLength());
    }
}
