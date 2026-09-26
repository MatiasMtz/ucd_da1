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
    public void Obtener_TeniendoUnCatalogoGuardado_DevuelveElCatalogo()
    {
        RepositorioCatalogoEnMemoria repositorio = new RepositorioCatalogoEnMemoria();
        Catalogo catalogo = new Catalogo
        {
            Nombre = NombreValido
        };

        repositorio.Guardar(catalogo);

        Assert.AreEqual(catalogo, repositorio.Obtener());
    }
}
