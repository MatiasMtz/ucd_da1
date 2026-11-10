using UCD.Persistencia.Equipamiento;
using UCD.Dominio.Equipamiento;

namespace UCD.Persistencia.Tests.Equipamiento;

[TestClass]
public class RepositorioCatalogoEnMemoriaTest
{
    private const string NombreValido = "Equipamiento UCD";
    private const string OtroNombre = "Catálogo Campus Pocitos";
    private const int IdInexistente = 99;
    private const string NombreTipo = "Notebook Lenovo ThinkPad T14";
    private const int DuracionValida = 5;
    private const string IdentificacionValida = "NTB-0001";
    private const string OtraIdentificacion = "NTB-0002";
    private const string UbicacionValida = "Depósito Central";
    private const string NumeroSerieValido = "PF3A7X21";
    private const string NumeroSerieEnMinusculas = "pf3a7x21";
    private const string OtroNumeroSerie = "XK99Z001";
    private const string NombreValidoEnMayusculas = "EQUIPAMIENTO UCD";

    private Catalogo catalogoInicial = null!;
    private RepositorioCatalogoEnMemoria repositorio = null!;

    [TestInitialize]
    public void Inicializar()
    {
        catalogoInicial = new Catalogo { Nombre = NombreValido };
        repositorio = new RepositorioCatalogoEnMemoria(catalogoInicial);
    }

    private void AgregarUnidadAlCatalogoInicial()
    {
        var tipo = new TipoEquipamiento
        {
            Nombre = NombreTipo,
            DuracionMaximaDias = DuracionValida,
            Categoria = Categoria.Computacion
        };
        catalogoInicial.AgregarTipoEquipamiento(tipo);
        tipo.AgregarUnidadFisica(new UnidadFisica(IdentificacionValida, UbicacionValida, NumeroSerieValido));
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

    [TestMethod]
    public void ExisteIdentificacion_IdentificacionDeUnaUnidad_DevuelveTrue()
    {
        AgregarUnidadAlCatalogoInicial();

        Assert.IsTrue(repositorio.ExisteIdentificacion(IdentificacionValida));
    }

    [TestMethod]
    public void ExisteIdentificacion_UnidadDeUnCatalogoEliminado_DevuelveTrue()
    {
        AgregarUnidadAlCatalogoInicial();
        catalogoInicial.Eliminar();

        Assert.IsTrue(repositorio.ExisteIdentificacion(IdentificacionValida));
    }

    [TestMethod]
    public void ExisteIdentificacion_IdentificacionSinUsar_DevuelveFalse()
    {
        AgregarUnidadAlCatalogoInicial();

        Assert.IsFalse(repositorio.ExisteIdentificacion(OtraIdentificacion));
    }

    [TestMethod]
    public void ExisteNumeroSerie_NumeroSerieDeUnaUnidad_DevuelveTrue()
    {
        AgregarUnidadAlCatalogoInicial();

        Assert.IsTrue(repositorio.ExisteNumeroSerie(NumeroSerieValido));
    }

    [TestMethod]
    public void ExisteNumeroSerie_NumeroSerieConOtrasMayusculas_DevuelveTrue()
    {
        AgregarUnidadAlCatalogoInicial();

        Assert.IsTrue(repositorio.ExisteNumeroSerie(NumeroSerieEnMinusculas));
    }

    [TestMethod]
    public void ExisteNumeroSerie_UnidadDeUnCatalogoEliminado_DevuelveTrue()
    {
        AgregarUnidadAlCatalogoInicial();
        catalogoInicial.Eliminar();

        Assert.IsTrue(repositorio.ExisteNumeroSerie(NumeroSerieValido));
    }

    [TestMethod]
    public void ExisteNumeroSerie_NumeroSerieSinUsar_DevuelveFalse()
    {
        AgregarUnidadAlCatalogoInicial();

        Assert.IsFalse(repositorio.ExisteNumeroSerie(OtroNumeroSerie));
    }
}
