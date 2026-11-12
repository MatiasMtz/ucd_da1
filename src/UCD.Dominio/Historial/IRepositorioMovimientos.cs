namespace UCD.Dominio.Historial;
using UCD.Dominio.Equipamiento;

public interface IRepositorioMovimientos
{
    void Agregar(Movimiento movimiento);

    IReadOnlyList<Movimiento> ObtenerTodos();

    IReadOnlyList<Movimiento> ObtenerDelCatalogo(Catalogo catalogo);

    IReadOnlyList<Movimiento> ObtenerEntre(DateTime desde, DateTime hasta);

    IReadOnlyList<MovimientoSolicitud> ObtenerSolicitudesEntre(DateTime desde, DateTime hasta);
}
