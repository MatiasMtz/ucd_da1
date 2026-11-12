using System.Text;

namespace UCD.Servicios.Exportacion;

public class GeneradorCsv : IGeneradorArchivos
{
    private const string Extension = ".csv";
    private const string Separador = ";";
    private const string FinDeLinea = "\r\n";

    public IReadOnlyList<ArchivoExportado> Generar(IReadOnlyList<TablaExportacion> tablas)
    {
        return tablas.Select(CrearArchivo).ToList();
    }

    private ArchivoExportado CrearArchivo(TablaExportacion tabla)
    {
        var texto = new StringBuilder();
        AgregarLinea(texto, tabla.Encabezados);
        foreach (var fila in tabla.Filas)
        {
            AgregarLinea(texto, fila);
        }

        return new ArchivoExportado(tabla.Nombre + Extension, Encoding.UTF8.GetBytes(texto.ToString()));
    }

    private void AgregarLinea(StringBuilder texto, IReadOnlyList<string> valores)
    {
        texto.Append(string.Join(Separador, valores)).Append(FinDeLinea);
    }
}
