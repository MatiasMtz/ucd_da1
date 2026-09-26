using UCD.Persistencia.Equipamiento;
using UCD.Dominio.Equipamiento;

namespace UCD.Persistencia.Equipamiento.Tests;

[TestClass]
public class RepositorioCatalogoEnMemoriaTest
{
    private const string NombreValido = "Equipamiento UCD";

    [TestMethod]
    public void Constructor_ConCatalogoInicial_ObtenerLoDevuelve()
    {
        Catalogo catalogo = new Catalogo
        {
            Nombre = NombreValido
        };

        RepositorioCatalogoEnMemoria repositorio = new RepositorioCatalogoEnMemoria(catalogo);

        Assert.AreEqual(catalogo, repositorio.Obtener());
    }

    [TestMethod]
    public void Obtener_GuardandoOtroCatalogoDistinto_DevuelveElCatalogo()
    {
        Catalogo catalogoInicial = new Catalogo
        {
            Nombre = NombreValido
        };
        Catalogo catalogoAGuardar = new Catalogo()
        {
            Nombre = "NuevoCatalogo"
        };
        RepositorioCatalogoEnMemoria repositorio = new RepositorioCatalogoEnMemoria(catalogoInicial);

        repositorio.Guardar(catalogoAGuardar);

        Assert.AreEqual(catalogoAGuardar, repositorio.Obtener());
    }

    [TestMethod]
    public void Constructor_Nulo_LanzaArgumentNullException()
    {
        Assert.ThrowsExactly<ArgumentNullException>(() => new RepositorioCatalogoEnMemoria(null!));
    }
}
