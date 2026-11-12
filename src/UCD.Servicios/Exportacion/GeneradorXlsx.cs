using ClosedXML.Excel;

namespace UCD.Servicios.Exportacion;

public class GeneradorXlsx : IGeneradorArchivos
{
    private const string NombreArchivo = "Histórico.xlsx";

    public IReadOnlyList<ArchivoExportado> Generar(IReadOnlyList<TablaExportacion> tablas)
    {
        using var libro = new XLWorkbook();
        foreach (var tabla in tablas)
        {
            libro.Worksheets.Add(tabla.Nombre);
        }

        using var memoria = new MemoryStream();
        libro.SaveAs(memoria);
        return [new ArchivoExportado(NombreArchivo, memoria.ToArray())];
    }
}
