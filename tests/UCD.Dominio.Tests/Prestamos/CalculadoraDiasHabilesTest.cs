using UCD.Dominio.Prestamos;

namespace UCD.Dominio.Tests.Prestamos;

[TestClass]
public class CalculadoraDiasHabilesTest
{
    private CalculadoraDiasHabiles calculadora = null!;

    [TestInitialize]
    public void Inicializar()
    {
        calculadora = new CalculadoraDiasHabiles([]);
    }

    [TestMethod]
    public void SumarDiasHabiles_LunesUnDia_DevuelveMartes()
    {
        var lunes = new DateTime(2026, 10, 5, 10, 0, 0);

        var resultado = calculadora.SumarDiasHabiles(lunes, 1);

        Assert.AreEqual(new DateTime(2026, 10, 6), resultado);
    }

    [TestMethod]
    public void SumarDiasHabiles_ViernesUnDia_DevuelveLunes()
    {
        var viernes = new DateTime(2026, 10, 9, 10, 0, 0);

        var resultado = calculadora.SumarDiasHabiles(viernes, 1);

        Assert.AreEqual(new DateTime(2026, 10, 12), resultado);
    }

    [TestMethod]
    public void SumarDiasHabiles_LunesCincoDias_DevuelveLunesSiguiente()
    {
        var lunes = new DateTime(2026, 10, 5, 10, 0, 0);

        var resultado = calculadora.SumarDiasHabiles(lunes, 5);

        Assert.AreEqual(new DateTime(2026, 10, 12), resultado);
    }

    [TestMethod]
    public void SumarDiasHabiles_SabadoUnDia_DevuelveLunes()
    {
        var sabado = new DateTime(2026, 10, 10, 10, 0, 0);

        var resultado = calculadora.SumarDiasHabiles(sabado, 1);

        Assert.AreEqual(new DateTime(2026, 10, 12), resultado);
    }

    [TestMethod]
    public void SumarDiasHabiles_DomingoUnDia_DevuelveLunes()
    {
        var domingo = new DateTime(2026, 10, 11, 10, 0, 0);

        var resultado = calculadora.SumarDiasHabiles(domingo, 1);

        Assert.AreEqual(new DateTime(2026, 10, 12), resultado);
    }

    [TestMethod]
    public void SumarDiasHabiles_DiaSiguienteEsFeriado_SalteaElFeriado()
    {
        var navidad = new DateTime(2026, 12, 25);
        var calculadoraConFeriados = new CalculadoraDiasHabiles([navidad]);
        var jueves = new DateTime(2026, 12, 24, 10, 0, 0);

        var resultado = calculadoraConFeriados.SumarDiasHabiles(jueves, 1);

        Assert.AreEqual(new DateTime(2026, 12, 28), resultado);
    }

    [TestMethod]
    public void SumarDiasHabiles_FeriadoCargadoConOtroAnio_SalteaElFeriado()
    {
        var anioNuevo2026 = new DateTime(2026, 1, 1);
        var calculadoraConFeriados = new CalculadoraDiasHabiles([anioNuevo2026]);
        var jueves = new DateTime(2026, 12, 31, 10, 0, 0);

        var resultado = calculadoraConFeriados.SumarDiasHabiles(jueves, 1);

        Assert.AreEqual(new DateTime(2027, 1, 4), resultado);
    }
}
