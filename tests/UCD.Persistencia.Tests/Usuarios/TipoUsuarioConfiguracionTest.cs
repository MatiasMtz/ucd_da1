using Microsoft.EntityFrameworkCore;
using UCD.Dominio.Usuarios.Tipos;

namespace UCD.Persistencia.Tests.Usuarios;

[TestClass]
public class TipoUsuarioConfiguracionTest
{
    private const string DiscriminadorDocente = "Docente";

    [TestMethod]
    public void Descripcion_EnElModelo_TieneElLargoMaximoDelDominio()
    {
        using var contexto = ContextoEnMemoria.Crear();

        var descripcion = contexto.Model.FindEntityType(typeof(TipoUsuario))?.FindProperty(nameof(TipoUsuario.Descripcion));

        Assert.AreEqual(TipoUsuario.LargoMaximoDescripcion, descripcion?.GetMaxLength());
    }

    [TestMethod]
    public void Docente_EnElModelo_SeDistingueConSuDiscriminador()
    {
        using var contexto = ContextoEnMemoria.Crear();

        var docente = contexto.Model.FindEntityType(typeof(Docente));

        Assert.AreEqual(DiscriminadorDocente, docente?.GetDiscriminatorValue());
    }

    [TestMethod]
    public void Descripcion_EnElModelo_EsRequerida()
    {
        using var contexto = ContextoEnMemoria.Crear();

        var descripcion = contexto.Model.FindEntityType(typeof(TipoUsuario))?.FindProperty(nameof(TipoUsuario.Descripcion));

        Assert.IsTrue(descripcion is not null && !descripcion.IsNullable);
    }
}
