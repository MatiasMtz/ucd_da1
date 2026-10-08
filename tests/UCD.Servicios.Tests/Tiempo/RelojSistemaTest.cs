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

    [TestMethod]
    public void Ahora_DevuelveElMomentoActual()
    {
        var reloj = new RelojSistema();
        DateTime antes = DateTime.Now;

        DateTime ahora = reloj.Ahora;

        Assert.IsTrue(ahora >= antes && ahora <= DateTime.Now);
    }
}
