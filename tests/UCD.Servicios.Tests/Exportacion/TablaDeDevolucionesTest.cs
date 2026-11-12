using UCD.Servicios.Exportacion;

namespace UCD.Servicios.Tests.Exportacion;

[TestClass]
public class TablaDeDevolucionesTest
{
    private TablaDeDevoluciones tablaDeDevoluciones = null!;

    [TestInitialize]
    public void Inicializar()
    {
        tablaDeDevoluciones = new TablaDeDevoluciones();
    }

    [TestMethod]
    public void Crear_SinDevoluciones_EsLaTablaDeDevolucionesConSusEncabezados()
    {
        var tabla = tablaDeDevoluciones.Crear([]);

        var encabezadosEsperados = new List<string>
        {
            "N.º de préstamo", "Catálogo", "Fecha de devolución", "Solicitante", "Tipo de equipamiento",
            "Registrada por", "Unidades devueltas"
        };
        Assert.AreEqual("Devoluciones", tabla.Nombre);
        CollectionAssert.AreEqual(encabezadosEsperados, tabla.Encabezados.ToList());
    }
}
