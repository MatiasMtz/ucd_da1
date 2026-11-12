using UCD.Dominio.Equipamiento;
using UCD.Dominio.Prestamos;
using UCD.Dominio.Usuarios;

namespace UCD.Servicios.Tests.Fakes;

internal class RepositorioPrestamosFake : IRepositorioPrestamos
{
    private readonly List<Prestamo> prestamos = new();
    private readonly List<Prestamo> actualizados = new();

    public IReadOnlyList<Prestamo> Actualizados => actualizados;

    public void Agregar(Prestamo prestamo)
    {
        prestamos.Add(prestamo);
    }

    public void Actualizar(Prestamo prestamo)
    {
        actualizados.Add(prestamo);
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

    public bool ExistenVigentesEnCatalogo(Catalogo catalogo)
    {
        return prestamos.Any(prestamo => prestamo.EstaVigente() && prestamo.Catalogo == catalogo);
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
