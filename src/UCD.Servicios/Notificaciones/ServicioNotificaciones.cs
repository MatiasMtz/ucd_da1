using UCD.Dominio.Notificaciones;
using UCD.Dominio.Prestamos;
using UCD.Dominio.Usuarios;
using UCD.Servicios.Excepciones;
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
        ValidarRepositorioNoNulo(repositorio);
        ValidarRepositorioPrestamosNoNulo(repositorioPrestamos);
        ValidarRelojNoNulo(reloj);

        this.repositorio = repositorio;
        this.repositorioPrestamos = repositorioPrestamos;
        this.reloj = reloj;
    }

    public void GenerarVencimientos(Usuario usuario)
    {
        ValidarUsuarioNoNulo(usuario);
        IReadOnlyList<Notificacion> noLeidas = repositorio.ObtenerNoLeidasDe(usuario);

        foreach (Prestamo prestamo in repositorioPrestamos.ObtenerTodos()
                     .Where(prestamo => prestamo.Solicitante == usuario && prestamo.EstaVencido(reloj.Ahora))
                     .Where(prestamo => !TieneVencimientoSinLeer(noLeidas, prestamo)))
        {
            repositorio.Agregar(new NotificacionVencimiento(reloj.Ahora, prestamo));
        }
    }

    public void NotificarAprobacion(Prestamo prestamo)
    {
        repositorio.Agregar(new NotificacionAprobacion(reloj.Ahora, prestamo));
    }

    public void NotificarRechazo(Prestamo prestamo)
    {
        repositorio.Agregar(new NotificacionRechazo(reloj.Ahora, prestamo));
    }

    public IReadOnlyList<Notificacion> ListarNoLeidas(Usuario usuario)
    {
        ValidarUsuarioNoNulo(usuario);

        return repositorio.ObtenerNoLeidasDe(usuario);
    }

    public void MarcarComoLeida(Usuario usuario, Notificacion notificacion)
    {
        ValidarUsuarioNoNulo(usuario);
        ValidarNotificacionNoNula(notificacion);
        ValidarQueSeaDestinatario(usuario, notificacion);

        notificacion.MarcarComoLeida();
        repositorio.Actualizar(notificacion);
    }

    private bool TieneVencimientoSinLeer(IReadOnlyList<Notificacion> noLeidas, Prestamo prestamo)
    {
        return noLeidas.OfType<NotificacionVencimiento>().Any(notificacion => notificacion.Prestamo == prestamo);
    }

    private void ValidarUsuarioNoNulo(Usuario usuario)
    {
        if (usuario is null)
        {
            throw new UsuarioNuloExcepcion("El usuario no puede ser nulo");
        }
    }

    private void ValidarNotificacionNoNula(Notificacion notificacion)
    {
        if (notificacion is null)
        {
            throw new NotificacionNulaExcepcion("La notificación no puede ser nula");
        }
    }

    private void ValidarQueSeaDestinatario(Usuario usuario, Notificacion notificacion)
    {
        if (notificacion.Destinatario != usuario)
        {
            throw new UsuarioNoAutorizadoExcepcion("Solo el destinatario puede marcar la notificación como leída");
        }
    }

    private void ValidarRepositorioNoNulo(IRepositorioNotificaciones repositorio)
    {
        if (repositorio is null)
        {
            throw new RepositorioNuloExcepcion("El repositorio de notificaciones no puede ser nulo");
        }
    }

    private void ValidarRepositorioPrestamosNoNulo(IRepositorioPrestamos repositorioPrestamos)
    {
        if (repositorioPrestamos is null)
        {
            throw new RepositorioNuloExcepcion("El repositorio de préstamos no puede ser nulo");
        }
    }

    private void ValidarRelojNoNulo(IReloj reloj)
    {
        if (reloj is null)
        {
            throw new RelojNuloExcepcion("El servicio de notificaciones necesita un reloj");
        }
    }
}
