namespace UCD.Servicios.Exportacion;

public class TablaExportacion
{
    public string Nombre { get; }

    public IReadOnlyList<string> Encabezados { get; }

    public IReadOnlyList<IReadOnlyList<string>> Filas { get; }

    public TablaExportacion(string nombre, IReadOnlyList<string> encabezados, IReadOnlyList<IReadOnlyList<string>> filas)
    {
        Nombre = nombre;
        Encabezados = encabezados;
        Filas = filas;
    }
}
