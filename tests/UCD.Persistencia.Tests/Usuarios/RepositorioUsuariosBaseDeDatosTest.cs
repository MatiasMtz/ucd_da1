using UCD.Dominio.Usuarios;
using UCD.Dominio.Usuarios.Tipos;
using UCD.Persistencia.Usuarios;

namespace UCD.Persistencia.Tests.Usuarios;

[TestClass]
public class RepositorioUsuariosBaseDeDatosTest
{
    private const string DniValido = "12345672";
    private const string EmailValido = "ana@ort.edu.uy";
    private const string DescripcionDocente = "Docente de la universidad";

    private ContextoUCD contexto = null!;
    private RepositorioUsuariosBaseDeDatos repositorio = null!;

    [TestInitialize]
    public void Inicializar()
    {
        contexto = ContextoEnMemoria.Crear();
        repositorio = new RepositorioUsuariosBaseDeDatos(contexto);
    }

    [TestCleanup]
    public void Limpiar()
    {
        contexto.Dispose();
    }

    [TestMethod]
    public void Agregar_UsuarioValido_SeRecuperaConSuDni()
    {
        repositorio.Agregar(CrearUsuarioDocente());
        contexto.ChangeTracker.Clear();

        var usuarioGuardado = contexto.Usuarios.FirstOrDefault(usuarioEnBase => usuarioEnBase.Email == EmailValido);

        Assert.AreEqual(DniValido, usuarioGuardado?.Dni);
    }

    [TestMethod]
    public void ObtenerPorEmail_UsuarioDocente_SeRecuperaConTipoDocente()
    {
        repositorio.Agregar(CrearUsuarioDocente());
        contexto.ChangeTracker.Clear();

        var usuarioRecuperado = repositorio.ObtenerPorEmail(EmailValido);

        Assert.IsInstanceOfType(usuarioRecuperado?.Tipo, typeof(Docente));
    }

    [TestMethod]
    public void ExisteDni_UsuarioGuardado_DevuelveTrue()
    {
        repositorio.Agregar(CrearUsuarioDocente());

        var existe = repositorio.ExisteDni(DniValido);

        Assert.IsTrue(existe);
    }

    [TestMethod]
    public void ExisteEmail_UsuarioGuardado_DevuelveTrue()
    {
        repositorio.Agregar(CrearUsuarioDocente());

        var existe = repositorio.ExisteEmail(EmailValido);

        Assert.IsTrue(existe);
    }

    [TestMethod]
    public void ExisteEmail_MismoEmailEnMayusculas_DevuelveTrue()
    {
        repositorio.Agregar(CrearUsuarioDocente());

        var existe = repositorio.ExisteEmail(EmailValido.ToUpper());

        Assert.IsTrue(existe);
    }

    [TestMethod]
    public void ObtenerPorEmail_MismoEmailEnMayusculas_DevuelveElUsuario()
    {
        repositorio.Agregar(CrearUsuarioDocente());

        var usuarioRecuperado = repositorio.ObtenerPorEmail(EmailValido.ToUpper());

        Assert.IsNotNull(usuarioRecuperado);
    }

    [TestMethod]
    public void ExisteEmail_EmailNoRegistrado_DevuelveFalse()
    {
        repositorio.Agregar(CrearUsuarioDocente());

        var existe = repositorio.ExisteEmail("otro@ort.edu.uy");

        Assert.IsFalse(existe);
    }

    [TestMethod]
    public void ExisteDni_DniNoRegistrado_DevuelveFalse()
    {
        repositorio.Agregar(CrearUsuarioDocente());

        var existe = repositorio.ExisteDni("45678905");

        Assert.IsFalse(existe);
    }

    [TestMethod]
    public void ObtenerTodos_UsuarioDocente_SeRecuperaConTipoDocente()
    {
        repositorio.Agregar(CrearUsuarioDocente());
        contexto.ChangeTracker.Clear();

        var usuarios = repositorio.ObtenerTodos();

        Assert.IsInstanceOfType(usuarios.FirstOrDefault()?.Tipo, typeof(Docente));
    }

    [TestMethod]
    public void ObtenerTodos_UnUsuarioGuardado_DevuelveUnUsuario()
    {
        repositorio.Agregar(CrearUsuarioDocente());

        var usuarios = repositorio.ObtenerTodos();

        Assert.HasCount(1, usuarios);
    }

    [TestMethod]
    public void Actualizar_UsuarioDesactivado_SeRecuperaDesactivado()
    {
        var usuario = CrearUsuarioDocente();
        repositorio.Agregar(usuario);
        usuario.Desactivar();

        repositorio.Actualizar(usuario);
        contexto.ChangeTracker.Clear();
        var usuarioRecuperado = repositorio.ObtenerPorEmail(EmailValido);

        Assert.IsFalse(usuarioRecuperado?.Activo);
    }

    [TestMethod]
    public void ContarActivosDelTipo_UnDocenteActivo_DevuelveUno()
    {
        var docente = CrearUsuarioDocente();
        repositorio.Agregar(docente);

        var cantidad = repositorio.ContarActivosDelTipo(docente.Tipo);

        Assert.AreEqual(1, cantidad);
    }

    [TestMethod]
    public void ContarActivosDelTipo_UsuarioDeOtroTipo_NoLoCuenta()
    {
        var docente = CrearUsuarioDocente();
        repositorio.Agregar(docente);
        var estudiante = new Usuario("45678905", "Juan", "Gómez", "otro@ort.edu.uy", "Contraseña1!");
        var tipoEstudiante = new Estudiante();
        tipoEstudiante.ActualizarDescripcion("Estudiante");
        estudiante.CambiarTipo(tipoEstudiante);
        repositorio.Agregar(estudiante);

        var cantidad = repositorio.ContarActivosDelTipo(docente.Tipo);

        Assert.AreEqual(1, cantidad);
    }

    [TestMethod]
    public void ContarActivosDelTipo_UsuarioDesactivado_NoLoCuenta()
    {
        var usuario = CrearUsuarioDocente();
        repositorio.Agregar(usuario);
        usuario.Desactivar();

        repositorio.Actualizar(usuario);
        var cantidad = repositorio.ContarActivosDelTipo(usuario.Tipo);

        Assert.AreEqual(0, cantidad);
    }

    private Usuario CrearUsuarioDocente()
    {
        var usuario = new Usuario(DniValido, "Ana", "Pérez", EmailValido, "Contraseña1!");
        var docente = new Docente();
        docente.ActualizarDescripcion(DescripcionDocente);
        usuario.CambiarTipo(docente);
        return usuario;
    }
}
