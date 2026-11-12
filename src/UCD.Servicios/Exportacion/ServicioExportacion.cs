using UCD.Dominio.Devoluciones;
using UCD.Dominio.Historial;
using UCD.Dominio.Usuarios;
using UCD.Dominio.Usuarios.Tipos;
using UCD.Servicios.Excepciones;

namespace UCD.Servicios.Exportacion;

public class ServicioExportacion : IServicioExportacion
{
    private readonly IRepositorioMovimientos repositorioMovimientos;
    private readonly IRepositorioDevoluciones repositorioDevoluciones;
    private readonly IReadOnlyList<IGeneradorArchivos> generadores;

    public ServicioExportacion(IRepositorioMovimientos repositorioMovimientos,
        IRepositorioDevoluciones repositorioDevoluciones, IEnumerable<IGeneradorArchivos> generadores)
    {
        this.repositorioMovimientos = repositorioMovimientos;
        this.repositorioDevoluciones = repositorioDevoluciones;
        this.generadores = generadores.ToList();
    }

    public IReadOnlyList<ArchivoExportado> Exportar(Usuario solicitante, DateTime desde, DateTime hasta)
    {
        ValidarPermiso(solicitante);
        ValidarRango(desde, hasta);
        IReadOnlyList<TablaExportacion> tablas =
        [
            new TablaDePrestamos().Crear(repositorioMovimientos.ObtenerSolicitudesEntre(desde, hasta)),
            new TablaDeDevoluciones().Crear(repositorioDevoluciones.ObtenerEntre(desde, hasta))
        ];
        return generadores.SelectMany(generador => generador.Generar(tablas)).ToList();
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
