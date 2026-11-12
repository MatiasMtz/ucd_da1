using UCD.Dominio.Usuarios.Tipos;
using UCD.Persistencia.Usuarios;

namespace UCD.Persistencia.Tests.Usuarios;

[TestClass]
public class RepositorioTiposUsuarioBaseDeDatosTest
{
    private const string DescripcionSinPermisos = "Usuario registrado sin tipo asignado";
    private const string DescripcionAdministrador = "Acceso completo al sistema";
    private const string DescripcionInicial = "Personal docente de la universidad";
    private const string DescripcionNueva = "Personal docente que solicita equipamiento para sus clases";

    private ContextoUCD contexto = null!;
    private RepositorioTiposUsuarioBaseDeDatos repositorio = null!;

    [TestInitialize]
    public void Inicializar()
    {
        contexto = ContextoEnMemoria.Crear();
        repositorio = new RepositorioTiposUsuarioBaseDeDatos(contexto);
    }

    [TestCleanup]
    public void Limpiar()
    {
        contexto.Dispose();
    }

    private Docente GuardarDocente()
    {
        var docente = new Docente();
        docente.ActualizarDescripcion(DescripcionInicial);
        contexto.TiposUsuario.Add(docente);
        contexto.SaveChanges();
        return docente;
    }

    [TestMethod]
    public void ObtenerTodos_DocenteGuardado_LoDevuelveComoDocente()
    {
        GuardarDocente();
        contexto.ChangeTracker.Clear();

        var tipos = repositorio.ObtenerTodos();

        Assert.IsInstanceOfType<Docente>(tipos.FirstOrDefault());
    }

    [TestMethod]
    public void Actualizar_DescripcionNueva_SeRecuperaDesdeLaBase()
    {
        var docente = GuardarDocente();
        docente.ActualizarDescripcion(DescripcionNueva);

        repositorio.Actualizar(docente);
        contexto.ChangeTracker.Clear();

        Assert.AreEqual(DescripcionNueva, contexto.TiposUsuario.First().Descripcion);
    }

    [TestMethod]
    public void ObtenerSinPermisos_VariosTiposGuardados_DevuelveElTipoSinPermisos()
    {
        GuardarDocente();
        GuardarSinPermisos();
        contexto.ChangeTracker.Clear();

        var tipo = repositorio.ObtenerSinPermisos();

        Assert.IsInstanceOfType<SinPermisos>(tipo);
    }

    [TestMethod]
    public void ObtenerAdministrador_VariosTiposGuardados_DevuelveElAdministrador()
    {
        GuardarDocente();
        GuardarAdministrador();
        contexto.ChangeTracker.Clear();

        var tipo = repositorio.ObtenerAdministrador();

        Assert.IsInstanceOfType<Administrador>(tipo);
    }

    [TestMethod]
    public void ObtenerAdministrador_SinAdministradorGuardado_DevuelveNull()
    {
        GuardarDocente();
        contexto.ChangeTracker.Clear();

        var tipo = repositorio.ObtenerAdministrador();

        Assert.IsNull(tipo);
    }

    private void GuardarSinPermisos()
    {
        var sinPermisos = new SinPermisos();
        sinPermisos.ActualizarDescripcion(DescripcionSinPermisos);
        contexto.TiposUsuario.Add(sinPermisos);
        contexto.SaveChanges();
    }

    private void GuardarAdministrador()
    {
        var administrador = new Administrador();
        administrador.ActualizarDescripcion(DescripcionAdministrador);
        contexto.TiposUsuario.Add(administrador);
        contexto.SaveChanges();
    }
}
