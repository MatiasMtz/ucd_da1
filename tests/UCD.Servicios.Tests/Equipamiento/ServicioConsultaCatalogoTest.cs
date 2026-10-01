using UCD.Dominio.Equipamiento;
using UCD.Servicios.Equipamiento;
using UCD.Servicios.Tests.Fakes;

namespace UCD.Servicios.Tests.Equipamiento;

[TestClass]
public class ServicioConsultaCatalogoTest
{
    private const int CantidadCategoriaComputacion = 3;
    private const int CantidadCategoriaElectronica = 2;
    private const int CantidadCategoriaLaboratorio = 1;

    private static TipoEquipamiento CrearTipoEquipamientoDe(Categoria categoria)
    {
        string equipamientoComputacionUcd;
        return new TipoEquipamiento
        {
            Nombre = "Equipamiento UCD",
            Categoria = categoria,
            DuracionMaximaDias = 5
        };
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
        var catalogoValido = new Catalogo{Nombre = "Nuevo Catálogo UCD"};
        var repositorioFake = new RepositorioCatalogoFake();

        var tipoEquipamiento1 = CrearTipoEquipamientoDe(Categoria.Computacion);
        var tipoEquipamiento2 = CrearTipoEquipamientoDe(Categoria.Computacion);
        var tipoEquipamiento3 = CrearTipoEquipamientoDe(Categoria.Computacion);
        var tipoEquipamiento4 = CrearTipoEquipamientoDe(Categoria.Electronica);
        var tipoEquipamiento5 = CrearTipoEquipamientoDe(Categoria.Electronica);
        var tipoEquipamiento6 = CrearTipoEquipamientoDe(Categoria.Laboratorio);
        catalogoValido.AgregarTipoEquipamiento(tipoEquipamiento4);
        catalogoValido.AgregarTipoEquipamiento(tipoEquipamiento5);
        catalogoValido.AgregarTipoEquipamiento(tipoEquipamiento1);
        catalogoValido.AgregarTipoEquipamiento(tipoEquipamiento2);
        catalogoValido.AgregarTipoEquipamiento(tipoEquipamiento3);
        catalogoValido.AgregarTipoEquipamiento(tipoEquipamiento6);
        repositorioFake.Guardar(catalogoValido);
        var servicioConsultaCatalogo = new ServicioConsultaCatalogo(repositorioFake);
        const Categoria categoriaABuscar = Categoria.Computacion;
        var tiposEncontradosConCategoria = servicioConsultaCatalogo.ConsultarPorCategoria(categoriaABuscar);

        Assert.HasCount(CantidadCategoriaComputacion, tiposEncontradosConCategoria);
        Assert.IsTrue(tiposEncontradosConCategoria.All(tipoEncontrado => tipoEncontrado.Categoria == categoriaABuscar));
    }
}
