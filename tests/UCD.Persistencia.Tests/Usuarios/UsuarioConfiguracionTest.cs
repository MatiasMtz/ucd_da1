using Microsoft.EntityFrameworkCore;
using UCD.Dominio.Usuarios;
using UCD.Dominio.Usuarios.Tipos;

namespace UCD.Persistencia.Tests.Usuarios;

[TestClass]
public class UsuarioConfiguracionTest
{
    [TestMethod]
    public void Dni_EnElModelo_EsUnico()
    {
        using var contexto = ContextoEnMemoria.Crear();

        var entidadUsuario = contexto.Model.FindEntityType(typeof(Usuario));
        var indiceDni = entidadUsuario?.GetIndexes()
            .FirstOrDefault(indice => indice.Properties.Any(propiedad => propiedad.Name == nameof(Usuario.Dni)));

        Assert.IsTrue(indiceDni is not null && indiceDni.IsUnique);
    }

    [TestMethod]
    public void Email_EnElModelo_EsUnico()
    {
        using var contexto = ContextoEnMemoria.Crear();

        var entidadUsuario = contexto.Model.FindEntityType(typeof(Usuario));
        var indiceEmail = entidadUsuario?.GetIndexes()
            .FirstOrDefault(indice => indice.Properties.Any(propiedad => propiedad.Name == nameof(Usuario.Email)));

        Assert.IsTrue(indiceEmail is not null && indiceEmail.IsUnique);
    }

    [TestMethod]
    public void Contraseña_EnElModelo_EstaMapeada()
    {
        using var contexto = ContextoEnMemoria.Crear();

        var entidadUsuario = contexto.Model.FindEntityType(typeof(Usuario));
        var propiedadContraseña = entidadUsuario?.FindProperty("Contraseña");

        Assert.IsNotNull(propiedadContraseña);
    }

    [TestMethod]
    public void Relacion_EnElModelo_NoBorraEnCascada()
    {
        using var contexto = ContextoEnMemoria.Crear();

        var entidadUsuario = contexto.Model.FindEntityType(typeof(Usuario));
        var claveForaneaTipo = entidadUsuario?.GetForeignKeys()
            .FirstOrDefault(claveForanea => claveForanea.PrincipalEntityType.ClrType == typeof(TipoUsuario));

        Assert.AreEqual(DeleteBehavior.Restrict, claveForaneaTipo?.DeleteBehavior);
    }
}
