using UCD.Dominio.Equipamiento;
using UCD.Dominio.Usuarios;

namespace UCD.Dominio.Prestamos;

public interface IRepositorioPrestamos
{
    void Agregar(Prestamo prestamo);
    void Actualizar(Prestamo prestamo);
    IReadOnlyList<Prestamo> ObtenerVigentesDe(Usuario usuario);
    IReadOnlyList<Prestamo> ObtenerDeSolicitante(Usuario usuario);
    IReadOnlyList<Prestamo> ObtenerEnEstado(EstadoPrestamo estado);
    IReadOnlyList<Prestamo> ObtenerActivosVencidosDe(Usuario usuario, DateTime ahora);
    IReadOnlyList<Prestamo> ObtenerTodosPorFechaDescendente();
    bool ExistenVigentesEnCatalogo(Catalogo catalogo);
}
