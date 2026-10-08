using UCD.Dominio.Devoluciones;
using UCD.Dominio.Prestamos;
using UCD.Dominio.Usuarios;
using UCD.Servicios.Excepciones;

namespace UCD.Servicios.Devoluciones;

public class ServicioDevoluciones : IServicioDevoluciones
{
    private readonly IRepositorioDevoluciones repositorio;

    public ServicioDevoluciones(IRepositorioDevoluciones repositorio)
    {
        ValidarRepositorioNoNulo(repositorio);

        this.repositorio = repositorio;
    }

    public Devolucion Registrar(Usuario registrador, Prestamo prestamo, DateTime fechaHora,
        IReadOnlyList<DetalleDevolucion> detalles)
    {
        var devolucion = new Devolucion(prestamo, registrador, fechaHora, detalles);
        repositorio.Agregar(devolucion);
        return devolucion;
    }

    private void ValidarRepositorioNoNulo(IRepositorioDevoluciones repositorio)
    {
        if (repositorio is null)
        {
            throw new RepositorioNuloExcepcion("El repositorio es obligatorio");
        }
    }
}
