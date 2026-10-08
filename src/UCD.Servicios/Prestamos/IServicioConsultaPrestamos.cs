using UCD.Dominio.Prestamos;
using UCD.Dominio.Usuarios;

namespace UCD.Servicios.Prestamos;

public interface IServicioConsultaPrestamos
{
    IReadOnlyList<Prestamo> ConsultarEstados(Usuario usuario);
}
