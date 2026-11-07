using Microsoft.EntityFrameworkCore;
using UCD.Dominio.Equipamiento;

namespace UCD.Persistencia.Tests.Equipamiento;

[TestClass]
public class CatalogoConfiguracionTest
{
    private const string NombreValido = "Electrónica";
    private const int LargoMaximoNombre = 80;

    [TestMethod]
    public void Guardar_CatalogoValido_SeRecuperaConSuNombre()
    {
        using var contexto = ContextoEnMemoria.Crear();
        contexto.Set<Catalogo>().Add(new Catalogo { Nombre = NombreValido });
        contexto.SaveChanges();
        contexto.ChangeTracker.Clear();

        var recuperado = contexto.Set<Catalogo>().Single();

        Assert.AreEqual(NombreValido, recuperado.Nombre);
    }

    [TestMethod]
    public void Nombre_EnElModelo_TieneElLargoMaximoDelDominio()
    {
        using var contexto = ContextoEnMemoria.Crear();

        var nombre = contexto.Model.FindEntityType(typeof(Catalogo))!.FindProperty(nameof(Catalogo.Nombre))!;

        Assert.AreEqual(LargoMaximoNombre, nombre.GetMaxLength());
    }

    [TestMethod]
    public void Relaciones_EnElModelo_NoBorranEnCascada()
    {
        using var contexto = ContextoEnMemoria.Crear();
        var tipo = contexto.Model.FindEntityType(typeof(TipoEquipamiento))!;
        var unidad = contexto.Model.FindEntityType(typeof(UnidadFisica))!;

        var claveAlCatalogo = tipo.GetForeignKeys().Single(clave => clave.PrincipalEntityType.ClrType == typeof(Catalogo));
        var claveAlTipo = unidad.GetForeignKeys().Single(clave => clave.PrincipalEntityType.ClrType == typeof(TipoEquipamiento));

        Assert.AreEqual(DeleteBehavior.Restrict, claveAlCatalogo.DeleteBehavior);
        Assert.AreEqual(DeleteBehavior.Restrict, claveAlTipo.DeleteBehavior);
    }
}
