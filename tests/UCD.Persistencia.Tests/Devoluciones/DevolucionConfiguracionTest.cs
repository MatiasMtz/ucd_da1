using UCD.Dominio.Devoluciones;

namespace UCD.Persistencia.Tests.Devoluciones;

[TestClass]
public class DevolucionConfiguracionTest
{
    [TestMethod]
    public void Clave_EnElModelo_EsUnIdSombra()
    {
        using var contexto = ContextoEnMemoria.Crear();
        var entidad = contexto.Model.FindEntityType(typeof(Devolucion));

        Assert.IsTrue(entidad?.FindPrimaryKey()?.Properties.Single().IsShadowProperty());
    }
}
