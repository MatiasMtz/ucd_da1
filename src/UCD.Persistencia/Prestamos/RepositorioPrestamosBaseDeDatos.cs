using Microsoft.EntityFrameworkCore;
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
        contexto.Prestamos.Update(prestamo);
        contexto.SaveChanges();
    }

    public IReadOnlyList<Prestamo> ObtenerVigentesDe(Usuario usuario)
    {
        return PrestamosConSusRelaciones()
            .Where(prestamo => prestamo.Solicitante.Id == usuario.Id)
            .Where(prestamo => prestamo.Estado != EstadoPrestamo.Rechazado && prestamo.Estado != EstadoPrestamo.Devuelto)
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
}
