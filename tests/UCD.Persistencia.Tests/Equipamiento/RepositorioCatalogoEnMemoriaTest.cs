using UCD.Persistencia.Equipamiento;
using UCD.Dominio.Equipamiento;

namespace UCD.Persistencia.Tests.Equipamiento;

[TestClass]
public class RepositorioCatalogoEnMemoriaTest
{
    private const string NombreValido = "Equipamiento UCD";
    private const string OtroNombre = "Catálogo Campus Pocitos";
    private const int IdInexistente = 99;
    private const string NombreValidoEnMayusculas = "EQUIPAMIENTO UCD";

    private Catalogo catalogoInicial = null!;
    private RepositorioCatalogoEnMemoria repositorio = null!;

    [TestInitialize]
    public void Inicializar()
    {
        catalogoInicial = new Catalogo { Nombre = NombreValido };
        repositorio = new RepositorioCatalogoEnMemoria(catalogoInicial);
    }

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

        [TestMethod]
    public void ObtenerNoEliminados_ConCatalogoInicial_LoIncluye()
    {
        IReadOnlyList<Catalogo> catalogos = repositorio.ObtenerNoEliminados();

        Assert.Contains(catalogoInicial, catalogos);
    }

    [TestMethod]
    public void Agregar_CatalogoNuevo_ApareceEnObtenerNoEliminados()
    {
        var catalogoNuevo = new Catalogo { Nombre = OtroNombre };

        repositorio.Agregar(catalogoNuevo);

        Assert.Contains(catalogoNuevo, repositorio.ObtenerNoEliminados());
    }

    [TestMethod]
    public void ObtenerNoEliminados_CatalogoEliminado_NoLoIncluye()
    {
        catalogoInicial.Eliminar();

        repositorio.Actualizar(catalogoInicial);

        Assert.DoesNotContain(catalogoInicial, repositorio.ObtenerNoEliminados());
    }

    [TestMethod]
    public void ObtenerPorId_IdDelCatalogoInicial_LoDevuelve()
    {
        Catalogo? encontrado = repositorio.ObtenerPorId(catalogoInicial.Id);

        Assert.AreSame(catalogoInicial, encontrado);
    }

    [TestMethod]
    public void ObtenerPorId_IdInexistente_DevuelveNull()
    {
        Catalogo? encontrado = repositorio.ObtenerPorId(IdInexistente);

        Assert.IsNull(encontrado);
    }

    [TestMethod]
    public void ObtenerPorId_CatalogoEliminado_DevuelveNull()
    {
        catalogoInicial.Eliminar();

        Catalogo? encontrado = repositorio.ObtenerPorId(catalogoInicial.Id);

        Assert.IsNull(encontrado);
    }

    [TestMethod]
    public void ExisteNombre_NombreDeUnCatalogo_DevuelveTrue()
    {
        Assert.IsTrue(repositorio.ExisteNombre(NombreValido));
    }

    [TestMethod]
    public void ExisteNombre_NombreConOtrasMayusculas_DevuelveTrue()
    {
        Assert.IsTrue(repositorio.ExisteNombre(NombreValidoEnMayusculas));
    }

    [TestMethod]
    public void ExisteNombre_NombreDeUnCatalogoEliminado_DevuelveFalse()
    {
        catalogoInicial.Eliminar();

        Assert.IsFalse(repositorio.ExisteNombre(NombreValido));
    }

    [TestMethod]
    public void ExisteNombre_NombreSinUsar_DevuelveFalse()
    {
        Assert.IsFalse(repositorio.ExisteNombre(OtroNombre));
    }
}
