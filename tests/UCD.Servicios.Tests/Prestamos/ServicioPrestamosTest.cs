using UCD.Dominio.Prestamos;
using UCD.Servicios.Excepciones;
using UCD.Servicios.Prestamos;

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
}
