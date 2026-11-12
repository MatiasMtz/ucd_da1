using System.Text;

namespace UCD.Servicios.Exportacion;

public class GeneradorCsv : IGeneradorArchivos
{
    private const string Extension = ".csv";
    private const string Separador = ";";
    private const string FinDeLinea = "\r\n";

    private const string Comilla = "\"";

    private static readonly char[] CaracteresQueObliganComillas = [';', '"', '\r', '\n'];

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

        byte[] contenido = [.. Encoding.UTF8.GetPreamble(), .. Encoding.UTF8.GetBytes(texto.ToString())];
        return new ArchivoExportado(tabla.Nombre + Extension, contenido);

    }

    private void AgregarLinea(StringBuilder texto, IReadOnlyList<string> valores)
    {
        texto.Append(string.Join(Separador, valores.Select(Campo))).Append(FinDeLinea);
    }

    private string Campo(string valor)
    {
        if (valor.IndexOfAny(CaracteresQueObliganComillas) < 0)
        {
            return valor;
        }

        return Comilla + valor.Replace(Comilla, Comilla + Comilla) + Comilla;
    }
}
