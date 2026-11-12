using System.Globalization;
using UCD.Dominio.Historial;

namespace UCD.Servicios.Exportacion;

public class TablaDePrestamos
{
    private const string NombreTabla = "Préstamos";
    private const string FormatoFechaHora = "yyyy-MM-dd HH:mm";
    private const string FormatoFecha = "yyyy-MM-dd";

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
            prestamo.Id.ToString(CultureInfo.InvariantCulture),
            prestamo.Catalogo?.Nombre ?? string.Empty,
            solicitud.FechaHora.ToString(FormatoFechaHora, CultureInfo.InvariantCulture),
            $"{prestamo.Solicitante.Nombre} {prestamo.Solicitante.Apellido}",
            prestamo.Solicitante.Email,
            prestamo.TipoEquipamiento.Nombre,
            prestamo.Cantidad.ToString(CultureInfo.InvariantCulture),
            prestamo.FechaInicio.ToString(FormatoFecha, CultureInfo.InvariantCulture),
            prestamo.FechaEsperadaDevolucion.ToString(FormatoFecha, CultureInfo.InvariantCulture),
            prestamo.Estado.ToString(),
            prestamo.Resolutor is null ? string.Empty : $"{prestamo.Resolutor.Nombre} {prestamo.Resolutor.Apellido}",
            prestamo.MotivoRechazo ?? string.Empty,
            string.Join(", ", prestamo.UnidadesAsignadas.Select(unidad => unidad.Identificacion))
        ];
    }
}
