using UCD.Dominio.Usuarios.Tipos;
using UCD.Persistencia.Usuarios;

namespace UCD.Persistencia.Tests.Usuarios;

[TestClass]
public class RepositorioTiposUsuarioEnMemoriaTest
{
    private const int CantidadDeTipos = 6;
    private const string DescripcionNueva = "Personal docente que solicita equipamiento para sus clases";

    private RepositorioTiposUsuarioEnMemoria repositorio = null!;

    [TestInitialize]
    public void Inicializar()
    {
        repositorio = new RepositorioTiposUsuarioEnMemoria();
    }

    [TestMethod]
    public void ObtenerTodos_RepositorioNuevo_DevuelveLosSeisTipos()
    {
        var tipos = repositorio.ObtenerTodos();

        Assert.HasCount(CantidadDeTipos, tipos);
    }

    [TestMethod]
    public void Actualizar_TipoModificado_SeObtieneConLaDescripcionNueva()
    {
        var docente = repositorio.ObtenerTodos().OfType<Docente>().Single();
        docente.ActualizarDescripcion(DescripcionNueva);

        repositorio.Actualizar(docente);

        Assert.AreEqual(DescripcionNueva, repositorio.ObtenerTodos().OfType<Docente>().Single().Descripcion);
    }
}
