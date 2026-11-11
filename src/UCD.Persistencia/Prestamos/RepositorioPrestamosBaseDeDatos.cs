using Microsoft.EntityFrameworkCore;
using UCD.Dominio.Prestamos;
using UCD.Dominio.Usuarios;

namespace UCD.Persistencia.Prestamos;

public class RepositorioPrestamosBaseDeDatos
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

    public IReadOnlyList<Prestamo> ObtenerVigentesDe(Usuario usuario)
    {
        return PrestamosConSusRelaciones()
            .Where(prestamo => prestamo.Solicitante.Id == usuario.Id)
            .Where(prestamo => prestamo.Estado != EstadoPrestamo.Rechazado && prestamo.Estado != EstadoPrestamo.Devuelto)
            .ToList();
    }

    private IQueryable<Prestamo> PrestamosConSusRelaciones()
    {
        return contexto.Prestamos
            .Include(prestamo => prestamo.TipoEquipamiento)
                .ThenInclude(tipo => tipo.Catalogo)
            .Include(prestamo => prestamo.UnidadesAsignadas);
    }
}
