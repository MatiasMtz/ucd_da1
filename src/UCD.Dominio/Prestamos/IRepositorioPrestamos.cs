namespace UCD.Dominio.Prestamos;

public interface IRepositorioPrestamos
{
    void Agregar(Prestamo prestamo);
    IReadOnlyList<Prestamo> ObtenerTodos();
}
