namespace UCD.Servicios.Exportacion;

public class GeneradorCsv : IGeneradorArchivos
{
    private const string Extension = ".csv";

    public IReadOnlyList<ArchivoExportado> Generar(IReadOnlyList<TablaExportacion> tablas)
    {
        return tablas.Select(tabla => new ArchivoExportado(tabla.Nombre + Extension, [])).ToList();
    }
}
