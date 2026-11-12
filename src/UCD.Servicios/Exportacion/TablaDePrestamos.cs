using UCD.Dominio.Historial;

namespace UCD.Servicios.Exportacion;

public class TablaDePrestamos
{
    private const string NombreTabla = "Préstamos";

    private static readonly IReadOnlyList<string> Encabezados =
    [
        "N.º de préstamo", "Catálogo", "Fecha de solicitud", "Solicitante", "Correo", "Tipo de equipamiento",
        "Cantidad", "Fecha de inicio", "Devolución esperada", "Estado", "Resuelto por", "Motivo de rechazo",
        "Unidades asignadas"
    ];

    public TablaExportacion Crear(IReadOnlyList<MovimientoSolicitud> solicitudes)
    {
        return new TablaExportacion(NombreTabla, Encabezados, []);
    }
}
