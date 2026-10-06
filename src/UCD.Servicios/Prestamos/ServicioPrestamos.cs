using UCD.Dominio.Prestamos;
using UCD.Servicios.Excepciones;

namespace UCD.Servicios.Prestamos;

public class ServicioPrestamos
{
    private readonly IRepositorioPrestamos repositorio;

    public ServicioPrestamos(IRepositorioPrestamos repositorio, CalculadoraDiasHabiles calculadora)
    {
        ValidarRepositorioNoNulo(repositorio);
        this.repositorio = repositorio;
    }

    private void ValidarRepositorioNoNulo(IRepositorioPrestamos repositorio)
    {
        if (repositorio is null)
        {
            throw new RepositorioNuloExcepcion("El repositorio de préstamos no puede ser nulo");
        }
    }
}
