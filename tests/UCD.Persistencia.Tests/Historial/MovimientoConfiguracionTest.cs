using Microsoft.EntityFrameworkCore;
using UCD.Dominio.Historial;

namespace UCD.Persistencia.Tests.Historial;

[TestClass]
public class MovimientoConfiguracionTest
{
    [TestMethod]
    public void Herencia_EnElModelo_UsaElTipoComoDiscriminador()
    {
        using var contexto = ContextoEnMemoria.Crear();
        var entidad = contexto.Model.FindEntityType(typeof(MovimientoPrestamo))!;

        Assert.AreEqual(TipoMovimiento.Prestamo, entidad.GetDiscriminatorValue());
    }

    [TestMethod]
    public void Tipo_EnElModelo_SeGuardaComoTexto()
    {
        using var contexto = ContextoEnMemoria.Crear();
        var entidad = contexto.Model.FindEntityType(typeof(Movimiento))!;

        Assert.AreEqual(typeof(string), entidad.FindProperty(nameof(Movimiento.Tipo))!.GetProviderClrType());
    }

    [TestMethod]
    public void Relaciones_EnElModelo_NoBorranEnCascada()
    {
        using var contexto = ContextoEnMemoria.Crear();
        var entidad = contexto.Model.FindEntityType(typeof(MovimientoPrestamo))!;

        Assert.IsTrue(entidad.GetForeignKeys().All(clave => clave.DeleteBehavior == DeleteBehavior.Restrict));
    }
}
