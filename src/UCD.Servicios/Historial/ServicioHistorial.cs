using UCD.Dominio.Historial;
using UCD.Dominio.Usuarios;
using UCD.Servicios.Excepciones;

namespace UCD.Servicios.Historial;

public class ServicioHistorial : IServicioHistorial
{
    private readonly IRepositorioMovimientos repositorio;

    public ServicioHistorial(IRepositorioMovimientos repositorio)
    {
        ValidarRepositorioNoNulo(repositorio);

        this.repositorio = repositorio;
    }

    public IReadOnlyList<Movimiento> Consultar(Usuario usuario)
    {
        return repositorio.ObtenerTodos();
    }

    private void ValidarRepositorioNoNulo(IRepositorioMovimientos repositorio)
    {
        if (repositorio is null)
        {
            throw new RepositorioNuloExcepcion("El repositorio es obligatorio");
        }
    }
}
