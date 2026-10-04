using UCD.Dominio.Equipamiento;
using UCD.Dominio.Usuarios;

namespace UCD.Dominio.Prestamos;

public class Prestamo
{
    public Usuario Solicitante { get; }
    public TipoEquipamiento TipoEquipamiento { get; }
    public int Cantidad { get; }
    public DateTime FechaInicio { get; }
    public EstadoPrestamo Estado { get; private set; }

    public Prestamo(Usuario solicitante, TipoEquipamiento tipoEquipamiento, int cantidad, DateTime fechaInicio)
    {
        Solicitante = solicitante;
        TipoEquipamiento = tipoEquipamiento;
        Cantidad = cantidad;
        FechaInicio = fechaInicio;
        Estado = EstadoPrestamo.Solicitado;
    }
}
