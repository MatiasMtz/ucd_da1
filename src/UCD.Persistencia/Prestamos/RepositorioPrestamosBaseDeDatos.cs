using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using UCD.Dominio.Equipamiento;
using UCD.Dominio.Prestamos;
using UCD.Dominio.Usuarios;

namespace UCD.Persistencia.Prestamos;

public class RepositorioPrestamosBaseDeDatos : IRepositorioPrestamos
{
    private readonly ContextoUCD contexto;

    public RepositorioPrestamosBaseDeDatos(ContextoUCD contexto)
    {
        this.contexto = contexto;
    }

    public void Agregar(Prestamo prestamo)
    {
        contexto.Prestamos.Add(prestamo);
        contexto.SaveChanges();
    }

    public void Actualizar(Prestamo prestamo)
    {
        if (contexto.Entry(prestamo).State == EntityState.Detached)
        {
            AdjuntarConSusCambios(prestamo);
        }

        contexto.SaveChanges();
    }

    public IReadOnlyList<Prestamo> ObtenerVigentesDe(Usuario usuario)
    {
        return Vigentes(PrestamosConSusRelaciones())
            .Where(prestamo => prestamo.Solicitante.Id == usuario.Id)
            .ToList();
    }

    public IReadOnlyList<Prestamo> ObtenerDeSolicitante(Usuario usuario)
    {
        return PrestamosConSusRelaciones()
            .Where(prestamo => prestamo.Solicitante.Id == usuario.Id)
            .ToList();
    }

    public IReadOnlyList<Prestamo> ObtenerEnEstado(EstadoPrestamo estado)
    {
        return PrestamosConSusRelaciones()
            .Where(prestamo => prestamo.Estado == estado)
            .ToList();
    }

    public IReadOnlyList<Prestamo> ObtenerActivosVencidosDe(Usuario usuario, DateTime ahora)
    {
        return PrestamosConSusRelaciones()
            .Where(prestamo => prestamo.Solicitante.Id == usuario.Id)
            .Where(prestamo => prestamo.Estado == EstadoPrestamo.Activo)
            .Where(prestamo => prestamo.FechaEsperadaDevolucion.Date < ahora.Date)
            .ToList();
    }

    public IReadOnlyList<Prestamo> ObtenerTodosPorFechaDescendente()
    {
        return PrestamosConSusRelaciones()
            .OrderByDescending(prestamo => prestamo.FechaInicio)
            .ToList();
    }

    public bool ExistenVigentesEnCatalogo(Catalogo catalogo)
    {
        return Vigentes(contexto.Prestamos)
            .Any(prestamo => prestamo.TipoEquipamiento.Catalogo!.Id == catalogo.Id);
    }

    private IQueryable<Prestamo> Vigentes(IQueryable<Prestamo> prestamos)
    {
        return prestamos
            .Where(prestamo => prestamo.Estado != EstadoPrestamo.Rechazado && prestamo.Estado != EstadoPrestamo.Devuelto);
    }

    private IQueryable<Prestamo> PrestamosConSusRelaciones()
    {
        return contexto.Prestamos
            .Include(prestamo => prestamo.Solicitante)
                .ThenInclude(solicitante => solicitante.Tipo)
            .Include(prestamo => prestamo.Resolutor)
            .Include(prestamo => prestamo.TipoEquipamiento)
                .ThenInclude(tipo => tipo.Catalogo)
            .Include(prestamo => prestamo.TipoEquipamiento)
                .ThenInclude(tipo => tipo.UnidadesFisicas)
            .Include(prestamo => prestamo.UnidadesAsignadas);
    }

    private void AdjuntarConSusCambios(Prestamo prestamo)
    {
        HashSet<int> unidadesYaGuardadas = contexto.Prestamos.AsNoTracking()
            .Where(guardado => guardado.Id == prestamo.Id)
            .SelectMany(guardado => guardado.UnidadesAsignadas.Select(unidad => unidad.Id))
            .ToHashSet();

        contexto.Prestamos.Attach(prestamo);
        contexto.Entry(prestamo).State = EntityState.Modified;
        foreach (UnidadFisica unidad in prestamo.UnidadesAsignadas)
        {
            contexto.Entry(unidad).State = EntityState.Modified;
        }

        foreach (EntityEntry<Dictionary<string, object>> asignacion in AsignacionesDe(prestamo))
        {
            asignacion.State = unidadesYaGuardadas.Contains((int)asignacion.Entity[PrestamoConfiguracion.ColumnaUnidad])
                ? EntityState.Unchanged
                : EntityState.Added;
        }
    }

    private IEnumerable<EntityEntry<Dictionary<string, object>>> AsignacionesDe(Prestamo prestamo)
    {
        return contexto.ChangeTracker.Entries<Dictionary<string, object>>()
            .Where(asignacion => asignacion.Metadata.Name == PrestamoConfiguracion.TablaUnidadesAsignadas
                                 && (int)asignacion.Entity[PrestamoConfiguracion.ColumnaPrestamo] == prestamo.Id)
            .ToList();
    }
}
