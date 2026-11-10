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
        IReadOnlyList<Notificacion> noLeidas = repositorio.ObtenerNoLeidasDe(usuario);

        foreach (Prestamo prestamo in repositorioPrestamos.ObtenerTodos()
                     .Where(prestamo => prestamo.Solicitante == usuario && prestamo.EstaVencido(reloj.Ahora))
                     .Where(prestamo => !TieneVencimientoSinLeer(noLeidas, prestamo)))
        {
            repositorio.Agregar(new NotificacionVencimiento(reloj.Ahora, prestamo));
        }
    }

    public IReadOnlyList<Notificacion> ListarNoLeidas(Usuario usuario)
    {
        return repositorio.ObtenerNoLeidasDe(usuario);
    }

    public void MarcarComoLeida(Usuario usuario, Notificacion notificacion)
    {
        notificacion.MarcarComoLeida();
        repositorio.Actualizar(notificacion);
    }

    private bool TieneVencimientoSinLeer(IReadOnlyList<Notificacion> noLeidas, Prestamo prestamo)
    {
        return noLeidas.OfType<NotificacionVencimiento>().Any(notificacion => notificacion.Prestamo == prestamo);
    }
}
