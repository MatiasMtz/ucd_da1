namespace UCD.Servicios.Exportacion;

public class ArchivoExportado
{
    public string Nombre { get; }

    public byte[] Contenido { get; }

    public ArchivoExportado(string nombre, byte[] contenido)
    {
        Nombre = nombre;
        Contenido = contenido;
    }
}
