using UCD.Dominio.Usuarios;
using UCD.Dominio.Usuarios.Tipos;
using UCD.Persistencia.Usuarios;

namespace UCD.Persistencia.Tests.Usuarios;

[TestClass]
public class RepositorioUsuariosBaseDeDatosTest
{
    private const string DniValido = "12345672";
    private const string EmailValido = "ana@ort.edu.uy";

    [TestMethod]
    public void Agregar_UsuarioValido_SeRecuperaConSuDni()
    {
        using var contexto = ContextoEnMemoria.Crear();
        var repositorio = new RepositorioUsuariosBaseDeDatos(contexto);
        var usuario = CrearUsuarioDocente();

        repositorio.Agregar(usuario);
        contexto.ChangeTracker.Clear();

        var usuarioGuardado = contexto.Usuarios.FirstOrDefault(usuarioEnBase => usuarioEnBase.Email == EmailValido);
        Assert.AreEqual(DniValido, usuarioGuardado?.Dni);
    }

    [TestMethod]
    public void ObtenerPorEmail_UsuarioDocente_SeRecuperaConTipoDocente()
    {
        using var contexto = ContextoEnMemoria.Crear();
        var repositorio = new RepositorioUsuariosBaseDeDatos(contexto);
        repositorio.Agregar(CrearUsuarioDocente());
        contexto.ChangeTracker.Clear();

        var usuarioRecuperado = repositorio.ObtenerPorEmail(EmailValido);

        Assert.IsInstanceOfType(usuarioRecuperado?.Tipo, typeof(Docente));
    }

    [TestMethod]
    public void ExisteDni_UsuarioGuardado_DevuelveTrue()
    {
        using var contexto = ContextoEnMemoria.Crear();
        var repositorio = new RepositorioUsuariosBaseDeDatos(contexto);
        repositorio.Agregar(CrearUsuarioDocente());

        var existe = repositorio.ExisteDni(DniValido);

        Assert.IsTrue(existe);
    }

    [TestMethod]
    public void ExisteEmail_UsuarioGuardado_DevuelveTrue()
    {
        using var contexto = ContextoEnMemoria.Crear();
        var repositorio = new RepositorioUsuariosBaseDeDatos(contexto);
        repositorio.Agregar(CrearUsuarioDocente());

        var existe = repositorio.ExisteEmail(EmailValido);

        Assert.IsTrue(existe);
    }

    [TestMethod]
    public void ObtenerTodos_UsuarioDocente_SeRecuperaConTipoDocente()
    {
        using var contexto = ContextoEnMemoria.Crear();
        var repositorio = new RepositorioUsuariosBaseDeDatos(contexto);
        repositorio.Agregar(CrearUsuarioDocente());
        contexto.ChangeTracker.Clear();

        var usuarios = repositorio.ObtenerTodos();

        Assert.IsInstanceOfType(usuarios.FirstOrDefault()?.Tipo, typeof(Docente));
    }

    [TestMethod]
    public void ObtenerTodos_UnUsuarioGuardado_DevuelveUnUsuario()
    {
        using var contexto = ContextoEnMemoria.Crear();
        var repositorio = new RepositorioUsuariosBaseDeDatos(contexto);
        repositorio.Agregar(CrearUsuarioDocente());

        var usuarios = repositorio.ObtenerTodos();

        Assert.AreEqual(1, usuarios.Count);
    }

    private Usuario CrearUsuarioDocente()
    {
        var usuario = new Usuario(DniValido, "Ana", "Pérez", EmailValido, "Contraseña1!");
        usuario.CambiarTipo(new Docente());
        return usuario;
    }
}
