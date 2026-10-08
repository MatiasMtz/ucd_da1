using UCD.Dominio.Prestamos;

namespace UCD.Persistencia.Prestamos;

public class RepositorioPrestamosEnMemoria : IRepositorioPrestamos
{
    private readonly List<Prestamo> prestamos = [];

    public void Agregar(Prestamo prestamo)
    {
    }

    public IReadOnlyList<Prestamo> ObtenerTodos()
    {
        return prestamos;
    }
}
