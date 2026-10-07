using UCD.Dominio.Excepciones;
using UCD.Dominio.Prestamos;
using UCD.Servicios.Excepciones;
using UCD.Servicios.Prestamos;
using UCD.Servicios.Tests.Fakes;

namespace UCD.Servicios.Tests.Prestamos;

[TestClass]
public class ServicioPrestamosTest
{
    private CalculadoraDiasHabiles calculadora = null!;

    [TestInitialize]
    public void Inicializar()
    {
        calculadora = new CalculadoraDiasHabiles([]);
    }

    [TestMethod]
    public void Constructor_RepositorioNulo_LanzaRepositorioNuloExcepcion()
    {
        Assert.ThrowsExactly<RepositorioNuloExcepcion>(() => new ServicioPrestamos(null!, calculadora));
    }

    [TestMethod]
    public void Constructor_CalculadoraNula_LanzaCalculadoraDiasHabilesNulaExcepcion()
    {
        var repositorio = new RepositorioPrestamosFake();

        Assert.ThrowsExactly<CalculadoraDiasHabilesNulaExcepcion>(() => new ServicioPrestamos(repositorio, null!));
    }
}
