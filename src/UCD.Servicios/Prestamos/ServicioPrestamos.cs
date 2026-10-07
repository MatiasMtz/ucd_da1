using UCD.Dominio.Excepciones;
using UCD.Dominio.Prestamos;
using UCD.Servicios.Excepciones;

namespace UCD.Servicios.Prestamos;

public class ServicioPrestamos
{
    private readonly IRepositorioPrestamos repositorio;
    private readonly CalculadoraDiasHabiles calculadora;

    public ServicioPrestamos(IRepositorioPrestamos repositorio, CalculadoraDiasHabiles calculadora)
    {
        ValidarRepositorioNoNulo(repositorio);
        ValidarCalculadoraNoNula(calculadora);
        this.repositorio = repositorio;
        this.calculadora = calculadora;
    }

    private void ValidarRepositorioNoNulo(IRepositorioPrestamos repositorio)
    {
        if (repositorio is null)
        {
            throw new RepositorioNuloExcepcion("El repositorio de préstamos no puede ser nulo");
        }
    }

    private void ValidarCalculadoraNoNula(CalculadoraDiasHabiles calculadora)
    {
        if (calculadora is null)
        {
            throw new CalculadoraDiasHabilesNulaExcepcion("El servicio de préstamos necesita una calculadora de días hábiles");
        }
    }
}
