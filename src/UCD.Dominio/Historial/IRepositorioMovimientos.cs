namespace UCD.Dominio.Historial;

public interface IRepositorioMovimientos
{
    void Agregar(Movimiento movimiento);
    IReadOnlyList<Movimiento> ObtenerTodos();
}
