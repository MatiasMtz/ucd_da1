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
        contexto.Devoluciones.Add(devolucion);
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
}
