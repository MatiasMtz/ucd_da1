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
}
