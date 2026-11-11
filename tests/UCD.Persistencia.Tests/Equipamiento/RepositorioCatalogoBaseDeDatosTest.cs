using UCD.Dominio.Equipamiento;
using UCD.Persistencia.Equipamiento;

namespace UCD.Persistencia.Tests.Equipamiento;

[TestClass]
public class RepositorioCatalogoBaseDeDatosTest
{
    private const string NombreCatalogo = "Nuevo Catalogo UCD";
    private const string NombreOtroCatalogo = "Otro Catalogo UCD";

    private const string NombreTipoEquipamiento = "Tipo Equipamiento UCD";
    private const Categoria CategoriaTipoEquipamiento = Categoria.Computacion;
    private const int DuracionMaximaDiasTipoEquipamiento = 5;

    private const string IdentificacionValida = "EQP-0042";
    private const string IdentificacionSinUso = "EQP-0043";
    private const string UbicacionValida = "Depósito Central";
    private const string NumeroSerieValido = "SN-123456";
    private const string NumeroSerieSinUso = "SN-654321";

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

    [TestMethod]
    public void ObtenerPorId_IdDeCatalogoExistente_DevuelveEseCatalogo()
    {
        var catalogo = new Catalogo { Nombre = NombreCatalogo };
        var otroCatalogo = new Catalogo { Nombre = NombreOtroCatalogo };
        repositorio.Agregar(catalogo);
        repositorio.Agregar(otroCatalogo);
        contexto.ChangeTracker.Clear();

        var catalogoBuscado = repositorio.ObtenerPorId(otroCatalogo.Id);

        Assert.AreEqual(NombreOtroCatalogo, catalogoBuscado?.Nombre);
    }

    [TestMethod]
    public void ObtenerPorId_IdDeCatalogoExistente_DevuelveTiposYUnidades()
    {
        var catalogo = CrearCatalogoConTipoYUnidad();
        repositorio.Agregar(catalogo);
        contexto.ChangeTracker.Clear();

        var catalogoObtenido = repositorio.ObtenerPorId(catalogo.Id);

        var primerTipo = catalogoObtenido?.TiposEquipamiento.FirstOrDefault();
        var primeraUnidad = primerTipo?.UnidadesFisicas.FirstOrDefault();
        Assert.AreEqual(IdentificacionValida, primeraUnidad?.Identificacion);
    }

    [TestMethod]
    public void ObtenerPorId_IdDeCatalogoEliminado_DevuelveNull()
    {
        var catalogo = new Catalogo { Nombre = NombreCatalogo };
        catalogo.Eliminar();
        repositorio.Agregar(catalogo);
        contexto.ChangeTracker.Clear();

        var catalogoObtenido = repositorio.ObtenerPorId(catalogo.Id);

        Assert.IsNull(catalogoObtenido);
    }

    [TestMethod]
    public void ObtenerNoEliminados_CatalogoEliminado_NoLoIncluye()
    {
        var catalogo = new Catalogo { Nombre = NombreCatalogo };
        var otroCatalogo = new Catalogo { Nombre = NombreOtroCatalogo };
        otroCatalogo.Eliminar();
        repositorio.Agregar(catalogo);
        repositorio.Agregar(otroCatalogo);
        contexto.ChangeTracker.Clear();

        var catalogosObtenidos = repositorio.ObtenerNoEliminados();

        var resultadoEsperado = new List<string> { NombreCatalogo };
        CollectionAssert.AreEqual(resultadoEsperado, catalogosObtenidos.Select(catalogoEnBase => catalogoEnBase.Nombre).ToList());
    }

    [TestMethod]
    public void ObtenerNoEliminados_CatalogoExistente_DevuelveTiposYUnidades()
    {
        var catalogo = CrearCatalogoConTipoYUnidad();
        repositorio.Agregar(catalogo);
        contexto.ChangeTracker.Clear();

        var catalogosObtenidos = repositorio.ObtenerNoEliminados();

        var primerCatalogo = catalogosObtenidos.FirstOrDefault();
        var primerTipo = primerCatalogo?.TiposEquipamiento.FirstOrDefault();
        var primeraUnidad = primerTipo?.UnidadesFisicas.FirstOrDefault();
        Assert.AreEqual(IdentificacionValida, primeraUnidad?.Identificacion);
    }

    [TestMethod]
    public void Actualizar_CatalogoEliminadoNoTrackeado_QuedaEliminadoEnLaBase()
    {
        var catalogo = new Catalogo { Nombre = NombreCatalogo };
        repositorio.Agregar(catalogo);
        contexto.ChangeTracker.Clear();
        catalogo.Eliminar();

        repositorio.Actualizar(catalogo);

        contexto.ChangeTracker.Clear();
        var catalogoGuardado = contexto.Catalogos.FirstOrDefault(catalogoEnBase => catalogoEnBase.Id == catalogo.Id);
        Assert.IsTrue(catalogoGuardado?.EstaEliminado);
    }

    [TestMethod]
    public void Actualizar_CatalogoEliminadoTrackeado_QuedaEliminadoEnLaBase()
    {
        var catalogo = new Catalogo { Nombre = NombreCatalogo };
        repositorio.Agregar(catalogo);
        catalogo.Eliminar();

        repositorio.Actualizar(catalogo);

        contexto.ChangeTracker.Clear();
        var catalogoGuardado = contexto.Catalogos.FirstOrDefault(catalogoEnBase => catalogoEnBase.Id == catalogo.Id);
        Assert.IsTrue(catalogoGuardado?.EstaEliminado);
    }

    [TestMethod]
    public void ExisteNombre_NombreDeUnCatalogo_DevuelveTrue()
    {
        var catalogo = new Catalogo { Nombre = NombreCatalogo };
        repositorio.Agregar(catalogo);
        contexto.ChangeTracker.Clear();

        var existe = repositorio.ExisteNombre(NombreCatalogo);

        Assert.IsTrue(existe);
    }

    [TestMethod]
    public void ExisteNombre_NombreConOtrasMayusculas_DevuelveTrue()
    {
        var catalogo = new Catalogo { Nombre = NombreCatalogo };
        repositorio.Agregar(catalogo);
        contexto.ChangeTracker.Clear();

        var existe = repositorio.ExisteNombre(NombreCatalogo.ToUpper());

        Assert.IsTrue(existe);
    }

    [TestMethod]
    public void ExisteNombre_NombreDeUnCatalogoEliminado_DevuelveFalse()
    {
        var catalogo = new Catalogo { Nombre = NombreCatalogo };
        catalogo.Eliminar();
        repositorio.Agregar(catalogo);
        contexto.ChangeTracker.Clear();

        var existe = repositorio.ExisteNombre(NombreCatalogo);

        Assert.IsFalse(existe);
    }

    [TestMethod]
    public void ExisteNombre_NombreSinUsar_DevuelveFalse()
    {
        var catalogo = CrearCatalogoConTipoYUnidad();
        repositorio.Agregar(catalogo);
        contexto.ChangeTracker.Clear();

        var existe = repositorio.ExisteNombre(NombreOtroCatalogo);

        Assert.IsFalse(existe);
    }

    [TestMethod]
    public void ExisteIdentificacion_UnidadDeUnCatalogoEliminado_DevuelveTrue()
    {
        var catalogo = CrearCatalogoConTipoYUnidad();
        catalogo.Eliminar();
        repositorio.Agregar(catalogo);
        contexto.ChangeTracker.Clear();

        var existe = repositorio.ExisteIdentificacion(IdentificacionValida);

        Assert.IsTrue(existe);
    }

    [TestMethod]
    public void ExisteIdentificacion_IdentificacionConOtrasMayusculas_DevuelveTrue()
    {
        var catalogo = CrearCatalogoConTipoYUnidad();
        repositorio.Agregar(catalogo);
        contexto.ChangeTracker.Clear();

        var existe = repositorio.ExisteIdentificacion(IdentificacionValida.ToLower());

        Assert.IsTrue(existe);
    }

    [TestMethod]
    public void ExisteIdentificacion_IdentificacionSinUsar_DevuelveFalse()
    {
        var catalogo = CrearCatalogoConTipoYUnidad();
        repositorio.Agregar(catalogo);
        contexto.ChangeTracker.Clear();

        var existe = repositorio.ExisteIdentificacion(IdentificacionSinUso);

        Assert.IsFalse(existe);
    }

    [TestMethod]
    public void ExisteNumeroSerie_UnidadDeUnCatalogoEliminado_DevuelveTrue()
    {
        var catalogo = CrearCatalogoConTipoYUnidad();
        catalogo.Eliminar();
        repositorio.Agregar(catalogo);
        contexto.ChangeTracker.Clear();

        var existe = repositorio.ExisteNumeroSerie(NumeroSerieValido);

        Assert.IsTrue(existe);
    }

    [TestMethod]
    public void ExisteNumeroSerie_NumeroSerieConOtrasMayusculas_DevuelveTrue()
    {
        var catalogo = CrearCatalogoConTipoYUnidad();
        repositorio.Agregar(catalogo);
        contexto.ChangeTracker.Clear();

        var existe = repositorio.ExisteNumeroSerie(NumeroSerieValido.ToLower());

        Assert.IsTrue(existe);
    }

    [TestMethod]
    public void ExisteNumeroSerie_NumeroSerieSinUsar_DevuelveFalse()
    {
        var catalogo = CrearCatalogoConTipoYUnidad();
        repositorio.Agregar(catalogo);
        contexto.ChangeTracker.Clear();

        var existe = repositorio.ExisteNumeroSerie(NumeroSerieSinUso);

        Assert.IsFalse(existe);
    }

    private static Catalogo CrearCatalogoConTipoYUnidad()
    {
        var catalogo = new Catalogo { Nombre = NombreCatalogo };
        var tipoEquipamiento = new TipoEquipamiento()
        {
            Nombre = NombreTipoEquipamiento,
            Categoria = CategoriaTipoEquipamiento,
            DuracionMaximaDias = DuracionMaximaDiasTipoEquipamiento
        };
        tipoEquipamiento.AgregarUnidadFisica(new UnidadFisica(
            IdentificacionValida, UbicacionValida, NumeroSerieValido));
        catalogo.AgregarTipoEquipamiento(tipoEquipamiento);
        return catalogo;
    }
}
