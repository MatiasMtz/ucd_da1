using UCD.Dominio.Devoluciones;
using UCD.Dominio.Historial;
using UCD.Dominio.Usuarios;

namespace UCD.Servicios.Exportacion;

public class ServicioExportacion : IServicioExportacion
{
    public ServicioExportacion(IRepositorioMovimientos repositorioMovimientos,
        IRepositorioDevoluciones repositorioDevoluciones, IEnumerable<IGeneradorArchivos> generadores)
    {
    }

    public IReadOnlyList<ArchivoExportado> Exportar(Usuario solicitante, DateTime desde, DateTime hasta)
    {
        throw new NotImplementedException();
    }
}
