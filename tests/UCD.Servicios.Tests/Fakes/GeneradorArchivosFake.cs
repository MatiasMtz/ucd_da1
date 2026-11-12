using UCD.Servicios.Exportacion;

namespace UCD.Servicios.Tests.Fakes;

internal class GeneradorArchivosFake : IGeneradorArchivos
{
    private readonly string nombreArchivo;

    public IReadOnlyList<TablaExportacion> TablasRecibidas { get; private set; } = [];

    public GeneradorArchivosFake(string nombreArchivo)
    {
        this.nombreArchivo = nombreArchivo;
    }

    public IReadOnlyList<ArchivoExportado> Generar(IReadOnlyList<TablaExportacion> tablas)
    {
        TablasRecibidas = tablas;
        return [new ArchivoExportado(nombreArchivo, [])];
    }
}
