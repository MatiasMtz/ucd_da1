using UCD.Dominio.Equipamiento;
using UCD.Servicios.Equipamiento;
using UCD.Servicios.Tests.Fakes;

namespace UCD.Servicios.Tests.Equipamiento;

[TestClass]
public class ServicioConsultaCatalogoTest
{
    private const int CantidadCategoriaComputacion = 3;

    private static TipoEquipamiento CrearTipoEquipamientoDe(Categoria categoria)
    {
        return new TipoEquipamiento
        {
            Nombre = "Equipamiento UCD",
            Categoria = categoria,
            DuracionMaximaDias = 5
        };
    }

    private static Catalogo CrearCatalogoConTiposDeVariasCategorias()
    {
        var catalogoValido = new Catalogo{Nombre = "Nuevo Catálogo UCD"};

        catalogoValido.AgregarTipoEquipamiento(CrearTipoEquipamientoDe(Categoria.Electronica));
        catalogoValido.AgregarTipoEquipamiento(CrearTipoEquipamientoDe(Categoria.Electronica));
        catalogoValido.AgregarTipoEquipamiento(CrearTipoEquipamientoDe(Categoria.Computacion));
        catalogoValido.AgregarTipoEquipamiento(CrearTipoEquipamientoDe(Categoria.Computacion));
        catalogoValido.AgregarTipoEquipamiento(CrearTipoEquipamientoDe(Categoria.Computacion));
        catalogoValido.AgregarTipoEquipamiento(CrearTipoEquipamientoDe(Categoria.Laboratorio));

        return catalogoValido;
    }

    private static ServicioConsultaCatalogo CrearServicioConCatalogoCargado()
    {
        var repositorioFake = new RepositorioCatalogoFake();
        var catalogo = CrearCatalogoConTiposDeVariasCategorias();
        repositorioFake.Guardar(catalogo);
        var servicioConsultaCatalogo = new ServicioConsultaCatalogo(repositorioFake);
        return servicioConsultaCatalogo;
    }

    [TestMethod]
    public void Constructor_RepositorioNulo_LanzaArgumentNullException()
    {
        Assert.ThrowsExactly<ArgumentNullException>(() => new ServicioConsultaCatalogo(null!));
    }

    [TestMethod]
    public void ConsultarPorCategoria_CatalogoSinTipos_DevuelveListaVacia()
    {
        var repositorioFake = new RepositorioCatalogoFake();
        var servicioConsultaCatalogo = new ServicioConsultaCatalogo(repositorioFake);
        const Categoria categoriaCualquiera = Categoria.Computacion;

        var tiposEncontrados = servicioConsultaCatalogo.ConsultarPorCategoria(categoriaCualquiera);

        Assert.IsEmpty(tiposEncontrados);
    }

    [TestMethod]
    public void ConsultarPorCategoria_CatalogoConVariasCategorias_DevuelveSoloLosDeLaCategoria()
    {
        var servicioConCatalogoCargado = CrearServicioConCatalogoCargado();
        const Categoria categoriaABuscar = Categoria.Computacion;

        var tiposEncontradosConCategoria = servicioConCatalogoCargado.ConsultarPorCategoria(categoriaABuscar);

        Assert.HasCount(CantidadCategoriaComputacion, tiposEncontradosConCategoria);
        Assert.IsTrue(tiposEncontradosConCategoria.All(tipoEncontrado => tipoEncontrado.Categoria == categoriaABuscar));
    }

    [TestMethod]
    public void ConsultarPorCategoria_CategoriaSinTipos_DevuelveListaVacia()
    {
        var servicioConCatalogoCargado = CrearServicioConCatalogoCargado();
        const Categoria categoriaABuscar = Categoria.Accesorios;

        var tiposEncontradosConCategoria = servicioConCatalogoCargado.ConsultarPorCategoria(categoriaABuscar);

        Assert.IsEmpty(tiposEncontradosConCategoria);
    }
}
