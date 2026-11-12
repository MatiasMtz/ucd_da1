using UCD.Dominio.Usuarios;

namespace UCD.Servicios.Exportacion;

public interface IServicioExportacion
{
    IReadOnlyList<ArchivoExportado> Exportar(Usuario solicitante, DateTime desde, DateTime hasta);
}
