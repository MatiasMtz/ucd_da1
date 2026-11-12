using UCD.Dominio.Historial;

namespace UCD.Servicios.Exportacion;

public class TablaDePrestamos
{
    private const string NombreTabla = "Préstamos";
    private const string SeparadorDeUnidades = ", ";

    private static readonly IReadOnlyList<string> Encabezados =
    [
        "N.º de préstamo", "Catálogo", "Fecha de solicitud", "Solicitante", "Correo", "Tipo de equipamiento",
        "Cantidad", "Fecha de inicio", "Devolución esperada", "Estado", "Resuelto por", "Motivo de rechazo",
        "Unidades asignadas"
    ];

    public TablaExportacion Crear(IReadOnlyList<MovimientoSolicitud> solicitudes)
    {
        return new TablaExportacion(NombreTabla, Encabezados, solicitudes.Select(FilaDe).ToList());
    }

    private IReadOnlyList<string> FilaDe(MovimientoSolicitud solicitud)
    {
        var prestamo = solicitud.Prestamo;
        return
        [
            TextoExportado.Numero(prestamo.Id),
            prestamo.Catalogo?.Nombre ?? string.Empty,
            TextoExportado.FechaHora(solicitud.FechaHora),
            TextoExportado.NombreDe(prestamo.Solicitante),
            prestamo.Solicitante.Email,
            prestamo.TipoEquipamiento.Nombre,
            TextoExportado.Numero(prestamo.Cantidad),
            TextoExportado.Fecha(prestamo.FechaInicio),
            TextoExportado.Fecha(prestamo.FechaEsperadaDevolucion),
            prestamo.Estado.ToString(),
            TextoExportado.NombreDe(prestamo.Resolutor),
            prestamo.MotivoRechazo ?? string.Empty,
            string.Join(SeparadorDeUnidades, prestamo.UnidadesAsignadas.Select(unidad => unidad.Identificacion))
        ];
    }
}
