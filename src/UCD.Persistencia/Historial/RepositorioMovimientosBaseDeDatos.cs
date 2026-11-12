using Microsoft.EntityFrameworkCore;
using UCD.Dominio.Equipamiento;
using UCD.Dominio.Historial;

namespace UCD.Persistencia.Historial;

public class RepositorioMovimientosBaseDeDatos : IRepositorioMovimientos
{
    private readonly ContextoUCD contexto;

    public RepositorioMovimientosBaseDeDatos(ContextoUCD contexto)
    {
        this.contexto = contexto;
    }

    public void Agregar(Movimiento movimiento)
    {
        contexto.Movimientos.Attach(movimiento);
        contexto.SaveChanges();
    }

    public IReadOnlyList<Movimiento> ObtenerTodos()
    {
        return MovimientosConSusRelaciones()
            .OrderByDescending(movimiento => movimiento.FechaHora)
            .ToList();
    }

    public IReadOnlyList<Movimiento> ObtenerDelCatalogo(Catalogo catalogo)
    {
        return MovimientosConSusRelaciones()
            .Where(movimiento => movimiento.Prestamo.TipoEquipamiento.Catalogo!.Id == catalogo.Id)
            .OrderByDescending(movimiento => movimiento.FechaHora)
            .ToList();
    }

    public IReadOnlyList<Movimiento> ObtenerEntre(DateTime desde, DateTime hasta)
    {
        return MovimientosConSusRelaciones()
            .Where(movimiento => movimiento.FechaHora.Date >= desde.Date && movimiento.FechaHora.Date <= hasta.Date)
            .ToList();
    }

    public IReadOnlyList<MovimientoSolicitud> ObtenerSolicitudesEntre(DateTime desde, DateTime hasta)
    {
        return SolicitudesConSusPrestamos()
            .Where(solicitud => solicitud.FechaHora.Date >= desde.Date && solicitud.FechaHora.Date <= hasta.Date)
            .ToList();
    }

    private IQueryable<Movimiento> MovimientosConSusRelaciones()
    {
        return contexto.Movimientos
            .Include(movimiento => movimiento.Prestamo)
            .ThenInclude(prestamo => prestamo.Solicitante)
            .Include(movimiento => movimiento.Prestamo)
            .ThenInclude(prestamo => prestamo.TipoEquipamiento)
            .ThenInclude(tipo => tipo.Catalogo)
            .Include(movimiento => ((MovimientoDeUnidad)movimiento).Unidad)
            .Include(movimiento => movimiento.Resolutor);
    }

    private IQueryable<MovimientoSolicitud> SolicitudesConSusPrestamos()
    {
        return contexto.Movimientos
            .OfType<MovimientoSolicitud>()
            .Include(solicitud => solicitud.Prestamo)
            .ThenInclude(prestamo => prestamo.Solicitante)
            .Include(solicitud => solicitud.Prestamo)
            .ThenInclude(prestamo => prestamo.TipoEquipamiento)
            .ThenInclude(tipo => tipo.Catalogo)
            .Include(solicitud => solicitud.Prestamo)
            .ThenInclude(prestamo => prestamo.Resolutor)
            .Include(solicitud => solicitud.Prestamo)
            .ThenInclude(prestamo => prestamo.UnidadesAsignadas);
    }
}
