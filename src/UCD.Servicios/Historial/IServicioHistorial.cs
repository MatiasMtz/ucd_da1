using UCD.Dominio.Equipamiento;
using UCD.Dominio.Historial;
using UCD.Dominio.Usuarios;

namespace UCD.Servicios.Historial;

public interface IServicioHistorial
{
    IReadOnlyList<Movimiento> ConsultarDelCatalogo(Usuario usuario, Catalogo catalogo);
}
