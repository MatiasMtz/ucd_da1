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
        List<object> modificadasYaGuardadas = ModificadasYaGuardadas(devolucion);
        contexto.Devoluciones.Attach(devolucion);
        foreach (object entidad in modificadasYaGuardadas)
        {
            contexto.Entry(entidad).State = EntityState.Modified;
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

    private List<object> ModificadasYaGuardadas(Devolucion devolucion)
    {
        IEnumerable<object> modificadas = devolucion.Detalles
            .Select(detalle => (object)detalle.Unidad)
            .Prepend(devolucion.Prestamo);
        return modificadas.Where(entidad => contexto.Entry(entidad).IsKeySet).ToList();
    }
}
