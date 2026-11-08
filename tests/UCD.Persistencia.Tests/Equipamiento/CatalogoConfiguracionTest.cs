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

    [TestMethod]
    public void Guardar_CatalogoConTipoYUnidad_SeRecuperanSusListas()
    {
        using var contexto = ContextoEnMemoria.Crear();
        var catalogo = new Catalogo { Nombre = "Informática" };
        var tipoEquipamiento = new TipoEquipamiento { Nombre = "Notebook", DuracionMaximaDias = 5, Categoria = Categoria.Computacion };
        tipoEquipamiento.AgregarUnidadFisica(new UnidadFisica("EQP-0042", "Depósito Central", "SN-123456"));
        catalogo.AgregarTipoEquipamiento(tipoEquipamiento);

        contexto.Set<Catalogo>().Add(catalogo);
        contexto.SaveChanges();
        contexto.ChangeTracker.Clear();
        var recuperado = contexto.Set<Catalogo>()
            .Include(c => c.TiposEquipamiento)
            .ThenInclude(t => t.UnidadesFisicas)
            .Single();

        Assert.AreEqual("EQP-0042", recuperado.TiposEquipamiento.Single().UnidadesFisicas.Single().Identificacion);
    }
}
