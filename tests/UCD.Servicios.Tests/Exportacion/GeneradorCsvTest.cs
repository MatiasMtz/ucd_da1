using System.Text;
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

    private static string LeerTexto(ArchivoExportado archivo)
    {
        using var lector = new StreamReader(new MemoryStream(archivo.Contenido), Encoding.UTF8);
        return lector.ReadToEnd();
    }

    [TestMethod]
    public void Generar_DosTablas_DevuelveUnCsvPorTabla()
    {
        var archivos = generador.Generar([prestamos, devoluciones]);

        var nombresEsperados = new List<string> { "Préstamos.csv", "Devoluciones.csv" };
        CollectionAssert.AreEqual(nombresEsperados, archivos.Select(archivo => archivo.Nombre).ToList());
    }

    [TestMethod]
    public void Generar_Tabla_SeparaLasColumnasConPuntoYComaYUnaLineaPorFila()
    {
        var archivo = generador.Generar([prestamos]).Single();

        Assert.AreEqual("N.º;Estado\r\n1;Activo\r\n", LeerTexto(archivo));
    }

    [TestMethod]
    public void Generar_Tabla_EmpiezaConLaMarcaUtf8ParaQueExcelMuestreLasTildes()
    {
        var archivo = generador.Generar([prestamos]).Single();

        CollectionAssert.AreEqual(Encoding.UTF8.GetPreamble(), archivo.Contenido.Take(3).ToArray());
    }

    [TestMethod]
    public void Generar_ValorConPuntoYComaOComillas_LoEncierraEntreComillas()
    {
        var tabla = new TablaExportacion("Préstamos", ["Motivo", "Observación"], [["Sin stock; volver luego", "Dice \"urgente\""]]);

        var archivo = generador.Generar([tabla]).Single();

        Assert.AreEqual("Motivo;Observación\r\n\"Sin stock; volver luego\";\"Dice \"\"urgente\"\"\"\r\n", LeerTexto(archivo));
    }
}
