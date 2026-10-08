using UCD.Dominio.Prestamos;

namespace UCD.Servicios.Tests.Fakes;

internal class RepositorioPrestamosFake : IRepositorioPrestamos
{
    private readonly List<Prestamo> prestamos = new();

    public void Agregar(Prestamo prestamo)
    {
        prestamos.Add(prestamo);
    }

    public IReadOnlyList<Prestamo> ObtenerTodos()
    {
        return prestamos;
    }
}
