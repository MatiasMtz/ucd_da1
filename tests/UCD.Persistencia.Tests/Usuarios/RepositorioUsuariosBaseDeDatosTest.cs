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

    private Usuario CrearUsuarioDocente()
    {
        var usuario = new Usuario(DniValido, "Ana", "Pérez", EmailValido, "Contraseña1!");
        usuario.CambiarTipo(new Docente());
        return usuario;
    }
}
