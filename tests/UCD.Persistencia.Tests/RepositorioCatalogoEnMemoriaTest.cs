using UCD.Persistencia.Equipamiento;
using UCD.Dominio.Equipamiento;

namespace UCD.Persistencia.Tests;

[TestClass]
public class RepositorioCatalogoEnMemoriaTest
{
    private const string NombreValido = "Equipamiento UCD";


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
