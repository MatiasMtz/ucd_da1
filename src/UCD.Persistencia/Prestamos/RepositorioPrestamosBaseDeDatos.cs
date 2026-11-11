using UCD.Dominio.Prestamos;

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
}
