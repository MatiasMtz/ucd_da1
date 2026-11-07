using Microsoft.EntityFrameworkCore.Metadata;
using UCD.Dominio.Equipamiento;

namespace UCD.Persistencia.Tests.Equipamiento;

[TestClass]
public class UnidadFisicaConfiguracionTest
{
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
}
