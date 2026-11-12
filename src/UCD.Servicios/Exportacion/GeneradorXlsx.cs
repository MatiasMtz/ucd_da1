using ClosedXML.Excel;

namespace UCD.Servicios.Exportacion;

public class GeneradorXlsx : IGeneradorArchivos
{
    private const string NombreArchivo = "Histórico.xlsx";
    private const int FilaEncabezados = 1;

    public IReadOnlyList<ArchivoExportado> Generar(IReadOnlyList<TablaExportacion> tablas)
    {
        using var libro = new XLWorkbook();
        foreach (var tabla in tablas)
        {
            AgregarHoja(libro, tabla);
        }

        using var memoria = new MemoryStream();
        libro.SaveAs(memoria);
        return [new ArchivoExportado(NombreArchivo, memoria.ToArray())];
    }

    private void AgregarHoja(XLWorkbook libro, TablaExportacion tabla)
    {
        var hoja = libro.Worksheets.Add(tabla.Nombre);
        EscribirFila(hoja, FilaEncabezados, tabla.Encabezados);
        for (var indice = 0; indice < tabla.Filas.Count; indice++)
        {
            EscribirFila(hoja, FilaEncabezados + indice + 1, tabla.Filas[indice]);
        }
    }

    private void EscribirFila(IXLWorksheet hoja, int numeroFila, IReadOnlyList<string> valores)
    {
        for (var indice = 0; indice < valores.Count; indice++)
        {
            hoja.Cell(numeroFila, indice + 1).Value = valores[indice];
        }
    }
}
