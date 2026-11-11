using UCD.Dominio.Prestamos;
using UCD.Dominio.Usuarios;

namespace UCD.Persistencia.Prestamos;

public class RepositorioPrestamosEnMemoria : IRepositorioPrestamos
{
    private readonly List<Prestamo> prestamos = [];

    public void Agregar(Prestamo prestamo)
    {
        prestamos.Add(prestamo);
    }

    public IReadOnlyList<Prestamo> ObtenerTodos()
    {
        return prestamos;
    }

    public IReadOnlyList<Prestamo> ObtenerVigentesDe(Usuario usuario)
    {
        return DeSolicitante(usuario)
            .Where(prestamo => prestamo.EstaVigente())
            .ToList();
    }

    public IReadOnlyList<Prestamo> ObtenerDeSolicitante(Usuario usuario)
    {
        return DeSolicitante(usuario).ToList();
    }

    public IReadOnlyList<Prestamo> ObtenerEnEstado(EstadoPrestamo estado)
    {
        return prestamos
            .Where(prestamo => prestamo.Estado == estado)
            .ToList();
    }

    public IReadOnlyList<Prestamo> ObtenerActivosVencidosDe(Usuario usuario, DateTime ahora)
    {
        return DeSolicitante(usuario)
            .Where(prestamo => prestamo.EstaVencido(ahora))
            .ToList();
    }

    public IReadOnlyList<Prestamo> ObtenerTodosPorFechaDescendente()
    {
        return prestamos
            .OrderByDescending(prestamo => prestamo.FechaInicio)
            .ToList();
    }

    private IEnumerable<Prestamo> DeSolicitante(Usuario usuario)
    {
        return prestamos.Where(prestamo => prestamo.Solicitante == usuario);
    }
}
