using UCD.Dominio.Notificaciones;
using UCD.Dominio.Prestamos;
using UCD.Dominio.Usuarios;
using UCD.Servicios.Tiempo;

namespace UCD.Servicios.Notificaciones;

public class ServicioNotificaciones : IServicioNotificaciones
{
    private readonly IRepositorioNotificaciones repositorio;
    private readonly IRepositorioPrestamos repositorioPrestamos;
    private readonly IReloj reloj;

    public ServicioNotificaciones(IRepositorioNotificaciones repositorio, IRepositorioPrestamos repositorioPrestamos,
        IReloj reloj)
    {
        this.repositorio = repositorio;
        this.repositorioPrestamos = repositorioPrestamos;
        this.reloj = reloj;
    }

    public void GenerarVencimientos(Usuario usuario)
    {
        foreach (Prestamo prestamo in repositorioPrestamos.ObtenerTodos()
                     .Where(prestamo => prestamo.Solicitante == usuario && prestamo.EstaVencido(reloj.Ahora)))
        {
            repositorio.Agregar(new NotificacionVencimiento(reloj.Ahora, prestamo));
        }
    }
}
