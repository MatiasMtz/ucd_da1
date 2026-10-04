using UCD.Dominio.Equipamiento;
using UCD.Dominio.Excepciones;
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
        ValidarSolicitante(solicitante);
        ValidarTipoEquipamiento(tipoEquipamiento);
        Solicitante = solicitante;
        TipoEquipamiento = tipoEquipamiento;
        Cantidad = cantidad;
        FechaInicio = fechaInicio;
        Estado = EstadoPrestamo.Solicitado;
    }

    private static void ValidarSolicitante(Usuario solicitante)
    {
        if (solicitante is null)
        {
            throw new SolicitanteNuloExcepcion("El préstamo debe tener un usuario solicitante");
        }
    }

    private static void ValidarTipoEquipamiento(TipoEquipamiento tipoEquipamiento)
    {
        if (tipoEquipamiento is null)
        {
            throw new TipoEquipamientoNuloExcepcion("El préstamo debe tener un tipo de equipamiento");
        }
    }
}
