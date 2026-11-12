using Microsoft.EntityFrameworkCore;
using UCD.Dominio.Notificaciones;
using UCD.Dominio.Prestamos;
using UCD.Dominio.Usuarios;

namespace UCD.Persistencia.Notificaciones;

public class RepositorioNotificacionesBaseDeDatos : IRepositorioNotificaciones
{
    private readonly ContextoUCD contexto;

    public RepositorioNotificacionesBaseDeDatos(ContextoUCD contexto)
    {
        this.contexto = contexto;
    }

    public void Agregar(Notificacion notificacion)
    {
        contexto.Notificaciones.Add(notificacion);
        contexto.SaveChanges();
    }

    public IReadOnlyList<Notificacion> ObtenerNoLeidasDe(Usuario destinatario)
    {
        return contexto.Notificaciones
            .Include(notificacion => notificacion.Prestamo)
            .ThenInclude(prestamo => prestamo.TipoEquipamiento)
            .Include(notificacion => notificacion.Prestamo)
            .ThenInclude(prestamo => prestamo.Solicitante)
            .Where(notificacion => notificacion.Prestamo.Solicitante.Id == destinatario.Id && !notificacion.Leida)
            .ToList();
    }

    public bool ExisteVencimientoSinLeer(Prestamo prestamo)
    {
        return contexto.Notificaciones
            .OfType<NotificacionVencimiento>()
            .Any(notificacion => notificacion.Prestamo.Id == prestamo.Id && !notificacion.Leida);
    }

    public void Actualizar(Notificacion notificacion)
    {
        if (contexto.Entry(notificacion).State == EntityState.Detached)
        {
            CopiarALaGuardada(notificacion);
        }

        contexto.SaveChanges();
    }

    private void CopiarALaGuardada(Notificacion notificacion)
    {
        Notificacion? guardada = contexto.Notificaciones.Find(notificacion.Id);
        if (guardada is not null)
        {
            contexto.Entry(guardada).CurrentValues.SetValues(notificacion);
        }
    }
}
