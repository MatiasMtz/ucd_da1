using UCD.Dominio.Devoluciones;
using UCD.Dominio.Historial;
using UCD.Dominio.Usuarios;
using UCD.Dominio.Usuarios.Tipos;
using UCD.Servicios.Excepciones;

namespace UCD.Servicios.Exportacion;

public class ServicioExportacion : IServicioExportacion
{
    public ServicioExportacion(IRepositorioMovimientos repositorioMovimientos,
        IRepositorioDevoluciones repositorioDevoluciones, IEnumerable<IGeneradorArchivos> generadores)
    {
    }

    public IReadOnlyList<ArchivoExportado> Exportar(Usuario solicitante, DateTime desde, DateTime hasta)
    {
        ValidarPermiso(solicitante);
        ValidarRango(desde, hasta);
        return [];
    }

    private void ValidarPermiso(Usuario solicitante)
    {
        if (solicitante is null)
        {
            throw new UsuarioNuloExcepcion("El usuario que realiza la operación es obligatorio");
        }

        if (!solicitante.TienePermiso(Permiso.ExportarHistorico))
        {
            throw new UsuarioNoAutorizadoExcepcion("El usuario no tiene permiso para exportar el histórico");
        }
    }

    private void ValidarRango(DateTime desde, DateTime hasta)
    {
        if (hasta.Date < desde.Date)
        {
            throw new RangoDeFechasInvalidoExcepcion("La fecha de fin no puede ser anterior a la de inicio");
        }
    }
}
