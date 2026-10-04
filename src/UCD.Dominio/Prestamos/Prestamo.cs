using UCD.Dominio.Equipamiento;
using UCD.Dominio.Excepciones;
using UCD.Dominio.Usuarios;
using UCD.Dominio.Usuarios.Tipos;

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
        ValidarSolicitanteHabilitado(solicitante);
        ValidarTipoEquipamientoActivo(tipoEquipamiento);
        ValidarCantidad(cantidad, solicitante);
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

    private static void ValidarSolicitanteHabilitado(Usuario solicitante)
    {
        if (!solicitante.TienePermiso(Permiso.SolicitarPrestamo))
        {
            throw new UsuarioNoHabilitadoExcepcion("El usuario no está habilitado para solicitar préstamos");
        }
    }

    private static void ValidarTipoEquipamientoActivo(TipoEquipamiento tipoEquipamiento)
    {
        if (!tipoEquipamiento.EstaActivo())
        {
            throw new TipoEquipamientoDiscontinuadoExcepcion("No se pueden solicitar préstamos de un tipo de equipamiento discontinuado");
        }
    }

    private static void ValidarCantidad(int cantidad, Usuario solicitante)
    {
        if (cantidad < 1)
        {
            throw new CantidadInvalidaExcepcion("La cantidad de unidades solicitadas debe ser al menos 1");
        }

        if (cantidad > solicitante.Tipo.MaxUnidadesPorPrestamo)
        {
            throw new CantidadInvalidaExcepcion($"La cantidad de unidades solicitadas no puede superar {solicitante.Tipo.MaxUnidadesPorPrestamo}");
        }
    }
}
