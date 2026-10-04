using UCD.Dominio.Prestamos;

namespace UCD.Dominio.Tests.Prestamos;

[TestClass]
public class CalculadoraDiasHabilesTest
{
    [TestMethod]
    public void SumarDiasHabiles_LunesUnDia_DevuelveMartes()
    {
        var lunes = new DateTime(2026, 10, 5, 10, 0, 0);

        var resultado = CalculadoraDiasHabiles.SumarDiasHabiles(lunes, 1);

        Assert.AreEqual(new DateTime(2026, 10, 6), resultado);
    }

    [TestMethod]
    public void SumarDiasHabiles_ViernesUnDia_DevuelveLunes()
    {
        var viernes = new DateTime(2026, 10, 9, 10, 0, 0);

        var resultado = CalculadoraDiasHabiles.SumarDiasHabiles(viernes, 1);

        Assert.AreEqual(new DateTime(2026, 10, 12), resultado);
    }
}
