using Microsoft.EntityFrameworkCore;
using UCD.Dominio.Devoluciones;
using UCD.Dominio.Equipamiento;
using UCD.Dominio.Prestamos;
using UCD.Dominio.Usuarios;

namespace UCD.Persistencia.Tests.Devoluciones;

[TestClass]
public class DevolucionConfiguracionTest
{
    [TestMethod]
    public void Clave_EnElModelo_EsUnIdSombra()
    {
        using var contexto = ContextoEnMemoria.Crear();
        var entidad = contexto.Model.FindEntityType(typeof(Devolucion));

        Assert.IsTrue(entidad?.FindPrimaryKey()?.Properties.Single().IsShadowProperty());
    }

    [TestMethod]
    public void PrestamoYRegistrador_EnElModelo_NoBorranEnCascada()
    {
        using var contexto = ContextoEnMemoria.Crear();
        var entidad = contexto.Model.FindEntityType(typeof(Devolucion))!;

        Assert.IsTrue(entidad.GetForeignKeys()
            .Where(clave => clave.PrincipalEntityType.ClrType == typeof(Prestamo)
                            || clave.PrincipalEntityType.ClrType == typeof(Usuario))
            .All(clave => clave.DeleteBehavior == DeleteBehavior.Restrict));
    }

    [TestMethod]
    public void UnidadDelDetalle_EnElModelo_NoBorraEnCascada()
    {
        using var contexto = ContextoEnMemoria.Crear();
        var entidad = contexto.Model.FindEntityType(typeof(DetalleDevolucion))!;

        Assert.AreEqual(DeleteBehavior.Restrict, entidad.GetForeignKeys()
            .Single(clave => clave.PrincipalEntityType.ClrType == typeof(UnidadFisica)).DeleteBehavior);
    }
}
