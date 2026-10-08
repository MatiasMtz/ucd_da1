using UCD.Dominio.Excepciones;
using UCD.Dominio.Prestamos;
using UCD.Dominio.Usuarios;
using UCD.Dominio.Usuarios.Tipos;

namespace UCD.Dominio.Devoluciones;

public class Devolucion
{
    private readonly List<DetalleDevolucion> detalles;

    public Prestamo Prestamo { get; private set; }
    public Usuario Registrador { get; private set; }
    public IReadOnlyList<DetalleDevolucion> Detalles => detalles;

    public Devolucion(Prestamo prestamo, Usuario registrador, DateTime fechaHora,
        IReadOnlyList<DetalleDevolucion> detalles)
    {
        ValidarPrestamo(prestamo);
        ValidarRegistrador(registrador);

        Prestamo = prestamo;
        Registrador = registrador;
        this.detalles = detalles.ToList();

        AplicarCondiciones();
        Prestamo.Devolver();
    }

    private void AplicarCondiciones()
    {
        foreach (var detalle in detalles)
        {
            detalle.AplicarCondicion();
        }
    }

    private void ValidarPrestamo(Prestamo prestamo)
    {
        if (prestamo is null)
        {
            throw new PrestamoNuloExcepcion("La devolución debe indicar el préstamo devuelto");
        }
    }

    private void ValidarRegistrador(Usuario registrador)
    {
        if (registrador is null)
        {
            throw new RegistradorNuloExcepcion("La devolución debe indicar quién la registra");
        }

        if (!registrador.TienePermiso(Permiso.RegistrarDevolucion))
        {
            throw new UsuarioNoHabilitadoExcepcion("El usuario no está habilitado para registrar devoluciones");
        }
    }
}
