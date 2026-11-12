using UCD.Dominio.Devoluciones;

namespace UCD.Servicios.Exportacion;

public class TablaDeDevoluciones
{
    private const string NombreTabla = "Devoluciones";

    private static readonly IReadOnlyList<string> Encabezados =
    [
        "N.º de préstamo", "Catálogo", "Fecha de devolución", "Solicitante", "Tipo de equipamiento",
        "Registrada por", "Unidades devueltas"
    ];

    public TablaExportacion Crear(IReadOnlyList<Devolucion> devoluciones)
    {
        return new TablaExportacion(NombreTabla, Encabezados, []);
    }
}
