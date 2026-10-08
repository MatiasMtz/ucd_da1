using UCD.Servicios.Tiempo;

namespace UCD.Servicios.Tests.Tiempo;

[TestClass]
public class RelojSistemaTest
{
    [TestMethod]
    public void Hoy_DevuelveLaFechaActualSinHora()
    {
        var reloj = new RelojSistema();

        Assert.AreEqual(DateTime.Today, reloj.Hoy);
    }
}
