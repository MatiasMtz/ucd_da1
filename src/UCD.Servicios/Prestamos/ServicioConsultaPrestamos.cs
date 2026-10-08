using UCD.Dominio.Prestamos;
using UCD.Dominio.Usuarios;
using UCD.Servicios.Excepciones;

namespace UCD.Servicios.Prestamos;

public class ServicioConsultaPrestamos : IServicioConsultaPrestamos
{
    private readonly IRepositorioPrestamos repositorio;

    public ServicioConsultaPrestamos(IRepositorioPrestamos repositorio)
    {
        ValidarRepositorioNoNulo(repositorio);

        this.repositorio = repositorio;
    }

    public IReadOnlyList<Prestamo> ConsultarEstados(Usuario usuario)
    {
        return repositorio.ObtenerTodos();
    }

    private void ValidarRepositorioNoNulo(IRepositorioPrestamos repositorio)
    {
        if (repositorio is null)
        {
            throw new RepositorioNuloExcepcion("El repositorio de préstamos es obligatorio");
        }
    }
}
