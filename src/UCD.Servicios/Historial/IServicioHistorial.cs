using UCD.Dominio.Historial;
using UCD.Dominio.Usuarios;

namespace UCD.Servicios.Historial;

public interface IServicioHistorial
{
    IReadOnlyList<Movimiento> Consultar(Usuario usuario);
}
