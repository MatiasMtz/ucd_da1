using UCD.Dominio.Equipamiento;
using UCD.Servicios.Equipamiento;
using UCD.Servicios.Tests.Fakes;

namespace UCD.Servicios.Tests.Equipamiento;

[TestClass]
public class ServicioConsultaCatalogoTest
{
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


}
