using UCD.Dominio.Auditoria;
using UCD.Dominio.Devoluciones;
using UCD.Dominio.Historial;
using UCD.Dominio.Prestamos;
using UCD.Dominio.Usuarios;
using UCD.Dominio.Usuarios.Tipos;
using UCD.Servicios.Auditoria;
using UCD.Servicios.Excepciones;

namespace UCD.Servicios.Devoluciones;

public class ServicioDevoluciones : IServicioDevoluciones
{
    private readonly IRepositorioDevoluciones repositorio;
    private readonly IRepositorioMovimientos repositorioMovimientos;
    private readonly IRepositorioPrestamos repositorioPrestamos;
    private readonly IServicioAuditoria servicioAuditoria;

    public ServicioDevoluciones(IRepositorioDevoluciones repositorio, IRepositorioMovimientos repositorioMovimientos,
        IRepositorioPrestamos repositorioPrestamos, IServicioAuditoria servicioAuditoria)
    {
        ValidarRepositorioNoNulo(repositorio);
        ValidarRepositorioMovimientosNoNulo(repositorioMovimientos);
        ValidarRepositorioPrestamosNoNulo(repositorioPrestamos);
        ValidarServicioAuditoriaNoNulo(servicioAuditoria);

        this.repositorio = repositorio;
        this.repositorioMovimientos = repositorioMovimientos;
        this.repositorioPrestamos = repositorioPrestamos;
        this.servicioAuditoria = servicioAuditoria;
    }

    public Devolucion Registrar(Usuario registrador, Prestamo prestamo, DateTime fechaHora,
        IReadOnlyList<DetalleDevolucion> detalles)
    {
        var devolucion = new Devolucion(prestamo, registrador, fechaHora, detalles);
        repositorioPrestamos.Actualizar(prestamo);
        repositorio.Agregar(devolucion);
        RegistrarMovimientos(devolucion);
        servicioAuditoria.Registrar(registrador, AccionesAuditoria.Devolucion);
        return devolucion;
    }

    public IReadOnlyList<Prestamo> ListarPrestamosActivos(Usuario usuario)
    {
        ValidarUsuarioNoNulo(usuario);
        ValidarPermisoDeDevolucion(usuario);

        return repositorioPrestamos.ObtenerEnEstado(EstadoPrestamo.Activo);
    }

    private void RegistrarMovimientos(Devolucion devolucion)
    {
        foreach (DetalleDevolucion detalle in devolucion.Detalles)
        {
            repositorioMovimientos.Agregar(new MovimientoDevolucion(devolucion.FechaHora,
                devolucion.Prestamo, detalle.Unidad));
        }
    }

    private void ValidarServicioAuditoriaNoNulo(IServicioAuditoria servicioAuditoria)
    {
        if (servicioAuditoria is null)
        {
            throw new ServicioNuloExcepcion("El servicio de auditoría no puede ser nulo");
        }
    }

    private void ValidarRepositorioNoNulo(IRepositorioDevoluciones repositorio)
    {
        if (repositorio is null)
        {
            throw new RepositorioNuloExcepcion("El repositorio es obligatorio");
        }
    }

    private void ValidarRepositorioMovimientosNoNulo(IRepositorioMovimientos repositorioMovimientos)
    {
        if (repositorioMovimientos is null)
        {
            throw new RepositorioNuloExcepcion("El repositorio de movimientos es obligatorio");
        }
    }

    private void ValidarUsuarioNoNulo(Usuario usuario)
    {
        if (usuario is null)
        {
            throw new UsuarioNuloExcepcion("El usuario es obligatorio");
        }
    }

    private void ValidarPermisoDeDevolucion(Usuario usuario)
    {
        if (!usuario.TienePermiso(Permiso.RegistrarDevolucion))
        {
            throw new UsuarioNoAutorizadoExcepcion("El usuario no tiene permiso para registrar devoluciones");
        }
    }

    private void ValidarRepositorioPrestamosNoNulo(IRepositorioPrestamos repositorioPrestamos)
    {
        if (repositorioPrestamos is null)
        {
            throw new RepositorioNuloExcepcion("El repositorio de préstamos es obligatorio");
        }
    }
}
