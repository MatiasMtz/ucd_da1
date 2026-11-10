using UCD.Dominio.Usuarios.Tipos;
using UCD.Persistencia.Usuarios;

namespace UCD.Persistencia.Tests.Usuarios;

[TestClass]
public class RepositorioTiposUsuarioEnMemoriaTest
{
    private const int CantidadDeTipos = 6;
    private const int PosicionPrimerTipo = 0;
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
    public void ObtenerSinPermisos_RepositorioNuevo_DevuelveElTipoSinPermisos()
    {
        var tipo = repositorio.ObtenerSinPermisos();

        Assert.IsInstanceOfType<SinPermisos>(tipo);
    }

    [TestMethod]
    public void Actualizar_TipoModificado_SeObtieneConLaDescripcionNueva()
    {
        var tipo = repositorio.ObtenerTodos()[PosicionPrimerTipo];
        tipo.ActualizarDescripcion(DescripcionNueva);

        repositorio.Actualizar(tipo);

        Assert.AreEqual(DescripcionNueva, repositorio.ObtenerTodos()[PosicionPrimerTipo].Descripcion);
    }
}
