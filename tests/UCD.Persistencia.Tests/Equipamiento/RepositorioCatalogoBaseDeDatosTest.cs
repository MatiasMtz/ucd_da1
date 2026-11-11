using UCD.Dominio.Equipamiento;
using UCD.Persistencia.Equipamiento;

namespace UCD.Persistencia.Tests.Equipamiento;

[TestClass]
public class RepositorioCatalogoBaseDeDatosTest
{
    private const string NombreCatalogo = "Nuevo Catalogo UCD";

    private ContextoUCD contexto = null!;
    private RepositorioCatalogoBaseDeDatos repositorio = null!;

    [TestInitialize]
    public void Inicializar()
    {
        contexto = ContextoEnMemoria.Crear();
        repositorio = new RepositorioCatalogoBaseDeDatos(contexto);
    }

    [TestCleanup]
    public void Limpiar()
    {
        contexto.Dispose();
    }

    [TestMethod]
    public void Agregar_CatalogoValido_QuedaGuardadoEnLaBase()
    {
        var catalogo = new Catalogo { Nombre = NombreCatalogo };

        repositorio.Agregar(catalogo);
        contexto.ChangeTracker.Clear();

        var catalogoGuardado = contexto.Catalogos.FirstOrDefault(catalogoEnBase => catalogoEnBase.Id == catalogo.Id);

        Assert.AreEqual(NombreCatalogo, catalogoGuardado?.Nombre);
    }
}
