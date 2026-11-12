using Microsoft.EntityFrameworkCore;
using UCD.Dominio.Devoluciones;

namespace UCD.Persistencia.Devoluciones;

public class RepositorioDevolucionesBaseDeDatos : IRepositorioDevoluciones
{
    private readonly ContextoUCD contexto;

    public RepositorioDevolucionesBaseDeDatos(ContextoUCD contexto)
    {
        this.contexto = contexto;
    }

    public void Agregar(Devolucion devolucion)
    {
        contexto.Devoluciones.Attach(devolucion);
        contexto.Entry(devolucion).State = EntityState.Added;
        foreach (DetalleDevolucion detalle in devolucion.Detalles)
        {
            contexto.Entry(detalle).State = EntityState.Added;
            contexto.Entry(detalle.Condicion).State = EntityState.Added;
        }

        contexto.SaveChanges();
    }

    public IReadOnlyList<Devolucion> ObtenerTodas()
    {
        return contexto.Devoluciones
            .Include(devolucion => devolucion.Prestamo)
            .Include(devolucion => devolucion.Registrador)
            .Include(devolucion => devolucion.Detalles)
            .ThenInclude(detalle => detalle.Unidad)
            .Include(devolucion => devolucion.Detalles)
            .ThenInclude(detalle => detalle.Condicion)
            .ToList();
    }

    public IReadOnlyList<Devolucion> ObtenerEntre(DateTime desde, DateTime hasta)
    {
        return contexto.Devoluciones
            .Include(devolucion => devolucion.Prestamo)
            .ThenInclude(prestamo => prestamo.Solicitante)
            .Include(devolucion => devolucion.Prestamo)
            .ThenInclude(prestamo => prestamo.TipoEquipamiento)
            .ThenInclude(tipo => tipo.Catalogo)
            .Include(devolucion => devolucion.Registrador)
            .Include(devolucion => devolucion.Detalles)
            .ThenInclude(detalle => detalle.Unidad)
            .Include(devolucion => devolucion.Detalles)
            .ThenInclude(detalle => detalle.Condicion)
            .Where(devolucion => devolucion.FechaHora.Date >= desde.Date && devolucion.FechaHora.Date <= hasta.Date)
            .ToList();
    }
}
