using UCD.Dominio.Devoluciones;
using UCD.Dominio.Historial;
using UCD.Dominio.Prestamos;
using UCD.Dominio.Usuarios;
using UCD.Servicios.Excepciones;

namespace UCD.Servicios.Devoluciones;

public class ServicioDevoluciones : IServicioDevoluciones
{
    private readonly IRepositorioDevoluciones repositorio;
    private readonly IRepositorioMovimientos repositorioMovimientos;

    public ServicioDevoluciones(IRepositorioDevoluciones repositorio, IRepositorioMovimientos repositorioMovimientos)
    {
        ValidarRepositorioNoNulo(repositorio);
        ValidarRepositorioMovimientosNoNulo(repositorioMovimientos);

        this.repositorio = repositorio;
        this.repositorioMovimientos = repositorioMovimientos;
    }

    public Devolucion Registrar(Usuario registrador, Prestamo prestamo, DateTime fechaHora,
        IReadOnlyList<DetalleDevolucion> detalles)
    {
        var devolucion = new Devolucion(prestamo, registrador, fechaHora, detalles);
        repositorio.Agregar(devolucion);
        RegistrarMovimientos(devolucion);
        return devolucion;
    }

    private void RegistrarMovimientos(Devolucion devolucion)
    {
        foreach (DetalleDevolucion detalle in devolucion.Detalles)
        {
            repositorioMovimientos.Agregar(new MovimientoDevolucion(devolucion.FechaHora,
                devolucion.Prestamo.Solicitante, detalle.Unidad));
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
}
