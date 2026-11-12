using UCD.Dominio.Notificaciones;

namespace UCD.Persistencia.Tests.Notificaciones;

[TestClass]
public class NotificacionConfiguracionTest
{
    private const string NombreClave = "Id";

    [TestMethod]
    public void Clave_EnElModelo_EsElId()
    {
        using var contexto = ContextoEnMemoria.Crear();
        var entidad = contexto.Model.FindEntityType(typeof(Notificacion));

        Assert.AreEqual(NombreClave, entidad?.FindPrimaryKey()?.Properties.Single().Name);
    }
}
