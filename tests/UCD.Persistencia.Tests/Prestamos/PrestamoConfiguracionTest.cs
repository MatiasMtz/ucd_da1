using Microsoft.EntityFrameworkCore;
using UCD.Dominio.Prestamos;

namespace UCD.Persistencia.Tests.Prestamos;

[TestClass]
public class PrestamoConfiguracionTest
{
    [TestMethod]
    public void Clave_EnElModelo_EsElId()
    {
        using var contexto = ContextoEnMemoria.Crear();
        var entidad = contexto.Model.FindEntityType(typeof(Prestamo))!;

        Assert.AreEqual(nameof(Prestamo.Id), entidad.FindPrimaryKey()!.Properties.Single().Name);
    }

    [TestMethod]
    public void UnidadesAsignadas_EnElModelo_SonMuchosAMuchos()
    {
        using var contexto = ContextoEnMemoria.Crear();
        var entidad = contexto.Model.FindEntityType(typeof(Prestamo))!;

        Assert.IsNotNull(entidad.FindSkipNavigation(nameof(Prestamo.UnidadesAsignadas)));
    }

    [TestMethod]
    public void Relaciones_EnElModelo_NoBorranEnCascada()
    {
        using var contexto = ContextoEnMemoria.Crear();
        var entidad = contexto.Model.FindEntityType(typeof(Prestamo))!;

        Assert.IsTrue(entidad.GetForeignKeys().All(clave => clave.DeleteBehavior == DeleteBehavior.Restrict));
    }

    [TestMethod]
    public void Estado_EnElModelo_SeGuardaComoTexto()
    {
        using var contexto = ContextoEnMemoria.Crear();
        var entidad = contexto.Model.FindEntityType(typeof(Prestamo))!;

        Assert.AreEqual(typeof(string), entidad.FindProperty(nameof(Prestamo.Estado))!.GetProviderClrType());
    }

    [TestMethod]
    public void UnidadesAsignadas_EnElModelo_NoBorranEnCascada()
    {
        using var contexto = ContextoEnMemoria.Crear();
        var tablaIntermedia = contexto.Model.FindEntityType("PrestamoUnidadFisica")!;

        Assert.IsTrue(tablaIntermedia.GetForeignKeys().All(clave => clave.DeleteBehavior == DeleteBehavior.Restrict));
    }
}
