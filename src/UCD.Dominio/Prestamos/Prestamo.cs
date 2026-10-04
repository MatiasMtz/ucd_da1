using UCD.Dominio.Equipamiento;
using UCD.Dominio.Usuarios;

namespace UCD.Dominio.Prestamos;

public class Prestamo
{
    public EstadoPrestamo Estado { get; private set; }

    public Prestamo(Usuario solicitante, TipoEquipamiento tipoEquipamiento, int cantidad, DateTime fechaInicio)
    {
        Estado = EstadoPrestamo.Solicitado;
    }
}
