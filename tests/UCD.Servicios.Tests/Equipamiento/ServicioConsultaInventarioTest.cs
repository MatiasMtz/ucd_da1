using UCD.Servicios.Equipamiento;
using UCD.Servicios.Excepciones;

namespace UCD.Servicios.Tests.Equipamiento;

[TestClass]
public class ServicioConsultaInventarioTest
{
    [TestMethod]
    public void Constructor_RepositorioNulo_LanzaRepositorioNuloExcepcion()
    {
        Assert.ThrowsExactly<RepositorioNuloExcepcion>(() => new ServicioConsultaInventario(null!));
    }
}
