using UCD.Dominio.Devoluciones;

namespace UCD.Servicios.Exportacion;

public class TablaDeDevoluciones
{
    private const string NombreTabla = "Devoluciones";
    private const string SeparadorDeUnidades = ", ";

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
            TextoExportado.Numero(prestamo.Id),
            prestamo.Catalogo?.Nombre ?? string.Empty,
            TextoExportado.FechaHora(devolucion.FechaHora),
            TextoExportado.NombreDe(prestamo.Solicitante),
            prestamo.TipoEquipamiento.Nombre,
            TextoExportado.NombreDe(devolucion.Registrador),
            string.Join(SeparadorDeUnidades, devolucion.Detalles.Select(DescripcionDe))
        ];
    }

    private string DescripcionDe(DetalleDevolucion detalle)
    {
        var descripcion = $"{detalle.Unidad.Identificacion}: {detalle.Condicion.Nombre}";
        return string.IsNullOrWhiteSpace(detalle.Observaciones) ? descripcion : $"{descripcion} ({detalle.Observaciones})";
    }
}
