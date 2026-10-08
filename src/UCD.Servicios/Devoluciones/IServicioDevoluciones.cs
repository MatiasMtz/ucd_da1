using UCD.Dominio.Devoluciones;
using UCD.Dominio.Prestamos;
using UCD.Dominio.Usuarios;

namespace UCD.Servicios.Devoluciones;

public interface IServicioDevoluciones
{
    Devolucion Registrar(Usuario registrador, Prestamo prestamo, DateTime fechaHora,
        IReadOnlyList<DetalleDevolucion> detalles);

    IReadOnlyList<Prestamo> ListarPrestamosActivos(Usuario usuario);
}
