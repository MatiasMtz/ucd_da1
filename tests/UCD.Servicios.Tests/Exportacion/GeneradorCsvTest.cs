using UCD.Servicios.Exportacion;

namespace UCD.Servicios.Tests.Exportacion;

[TestClass]
public class GeneradorCsvTest
{
    private readonly TablaExportacion prestamos = new("Préstamos", ["N.º", "Estado"], [["1", "Activo"]]);
    private readonly TablaExportacion devoluciones = new("Devoluciones", ["N.º"], [["1"]]);

    private GeneradorCsv generador = null!;

    [TestInitialize]
    public void Inicializar()
    {
        generador = new GeneradorCsv();
    }

    [TestMethod]
    public void Generar_DosTablas_DevuelveUnCsvPorTabla()
    {
        var archivos = generador.Generar([prestamos, devoluciones]);

        var nombresEsperados = new List<string> { "Préstamos.csv", "Devoluciones.csv" };
        CollectionAssert.AreEqual(nombresEsperados, archivos.Select(archivo => archivo.Nombre).ToList());
    }
}
