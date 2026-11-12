using System.Globalization;
using UCD.Dominio.Devoluciones;

namespace UCD.Servicios.Exportacion;

public class TablaDeDevoluciones
{
    private const string NombreTabla = "Devoluciones";
    private const string FormatoFechaHora = "yyyy-MM-dd HH:mm";

    private static readonly IReadOnlyList<string> Encabezados =
    [
        "N.º de préstamo", "Catálogo", "Fecha de devolución", "Solicitante", "Tipo de equipamiento",
        "Registrada por", "Unidades devueltas"
    ];

    public TablaExportacion Crear(IReadOnlyList<Devolucion> devoluciones)
    {
        return new TablaExportacion(NombreTabla, Encabezados, devoluciones.Select(FilaDe).ToList());
    }

    private IReadOnlyList<string> FilaDe(Devolucion devolucion)
    {
        var prestamo = devolucion.Prestamo;
        return
        [
            prestamo.Id.ToString(CultureInfo.InvariantCulture),
            prestamo.Catalogo?.Nombre ?? string.Empty,
            devolucion.FechaHora.ToString(FormatoFechaHora, CultureInfo.InvariantCulture),
            $"{prestamo.Solicitante.Nombre} {prestamo.Solicitante.Apellido}",
            prestamo.TipoEquipamiento.Nombre,
            $"{devolucion.Registrador.Nombre} {devolucion.Registrador.Apellido}",
            string.Join(", ", devolucion.Detalles.Select(DescripcionDe))
        ];
    }

    private string DescripcionDe(DetalleDevolucion detalle)
    {
        var descripcion = $"{detalle.Unidad.Identificacion}: {detalle.Condicion.Nombre}";
        return string.IsNullOrWhiteSpace(detalle.Observaciones) ? descripcion : $"{descripcion} ({detalle.Observaciones})";
    }
}
