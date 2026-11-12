namespace UCD.Servicios.Exportacion;

public interface IGeneradorArchivos
{
    IReadOnlyList<ArchivoExportado> Generar(IReadOnlyList<TablaExportacion> tablas);
}
