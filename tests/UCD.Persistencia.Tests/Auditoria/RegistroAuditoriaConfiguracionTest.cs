using Microsoft.EntityFrameworkCore;
using UCD.Dominio.Auditoria;
using UCD.Dominio.Usuarios;

namespace UCD.Persistencia.Tests.Auditoria;

[TestClass]
public class RegistroAuditoriaConfiguracionTest
{
    [TestMethod]
    public void RelacionConEjecutor_EnElModelo_EsOpcional()
    {
        using var contexto = ContextoEnMemoria.Crear();

        var claveForaneaEjecutor = contexto.Model.FindEntityType(typeof(RegistroAuditoria))?.GetForeignKeys()
            .FirstOrDefault(claveForanea => claveForanea.PrincipalEntityType.ClrType == typeof(Usuario));

        Assert.IsTrue(claveForaneaEjecutor is not null && !claveForaneaEjecutor.IsRequired);
    }

    [TestMethod]
    public void RelacionConEjecutor_EnElModelo_NoBorraEnCascada()
    {
        using var contexto = ContextoEnMemoria.Crear();

        var claveForaneaEjecutor = contexto.Model.FindEntityType(typeof(RegistroAuditoria))?.GetForeignKeys()
            .FirstOrDefault(claveForanea => claveForanea.PrincipalEntityType.ClrType == typeof(Usuario));

        Assert.AreEqual(DeleteBehavior.Restrict, claveForaneaEjecutor?.DeleteBehavior);
    }
}
