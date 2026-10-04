using UCD.Dominio.Equipamiento;
using UCD.Servicios.Excepciones;

namespace UCD.Servicios.Equipamiento;

public class ServicioConsultaInventario
{
    private readonly IRepositorioCatalogo repositorio;

    public ServicioConsultaInventario(IRepositorioCatalogo repositorio)
    {
        if (repositorio is null)
        {
            throw new RepositorioNuloExcepcion("El repositorio es obligatorio");
        }

        this.repositorio = repositorio;
    }
}
