using ClosedXML.Excel;
using UCD.Servicios.Exportacion;

namespace UCD.Servicios.Tests.Exportacion;

[TestClass]
public class GeneradorXlsxTest
{
    private readonly TablaExportacion prestamos = new("Préstamos", ["N.º", "Estado"], [["1", "Activo"]]);
    private readonly TablaExportacion devoluciones = new("Devoluciones", ["N.º"], [["1"]]);

    private GeneradorXlsx generador = null!;

    [TestInitialize]
    public void Inicializar()
    {
        generador = new GeneradorXlsx();
    }

    [TestMethod]
    public void Generar_DosTablas_DevuelveUnXlsxConUnaHojaPorTabla()
    {
        var archivo = generador.Generar([prestamos, devoluciones]).Single();

        using var libro = new XLWorkbook(new MemoryStream(archivo.Contenido));
        var hojasEsperadas = new List<string> { "Préstamos", "Devoluciones" };
        Assert.AreEqual("Histórico.xlsx", archivo.Nombre);
        CollectionAssert.AreEqual(hojasEsperadas, libro.Worksheets.Select(hoja => hoja.Name).ToList());
    }
}
