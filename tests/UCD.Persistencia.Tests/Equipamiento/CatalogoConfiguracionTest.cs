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
    [DataRow(typeof(TipoEquipamiento), typeof(Catalogo))]
    [DataRow(typeof(UnidadFisica), typeof(TipoEquipamiento))]
    public void Relacion_EnElModelo_NoBorraEnCascada(Type dependiente, Type principal)
    {
        using var contexto = ContextoEnMemoria.Crear();
        var claveForanea = contexto.Model.FindEntityType(dependiente)!
            .GetForeignKeys()
            .Single(clave => clave.PrincipalEntityType.ClrType == principal);

        Assert.AreEqual(DeleteBehavior.Restrict, claveForanea.DeleteBehavior);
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
