using Microsoft.EntityFrameworkCore;
using UCD.Dominio.Historial;
using UCD.Dominio.Equipamiento;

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
        contexto.Movimientos.Add(movimiento);
        contexto.SaveChanges();
    }

    public IReadOnlyList<Movimiento> ObtenerTodos()
    {
        return contexto.Movimientos.ToList();
    }

    public IReadOnlyList<Movimiento> ObtenerDelCatalogo(Catalogo catalogo)
    {
        return MovimientosConSusRelaciones()
            .Where(movimiento => movimiento.Prestamo.TipoEquipamiento.Catalogo!.Id == catalogo.Id)
            .OrderByDescending(movimiento => movimiento.FechaHora)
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

    public IReadOnlyList<Movimiento> ObtenerEntre(DateTime desde, DateTime hasta)
    {
        return MovimientosConSusRelaciones()
            .Where(movimiento => movimiento.FechaHora.Date >= desde.Date && movimiento.FechaHora.Date <= hasta.Date)
            .ToList();
    }
}
