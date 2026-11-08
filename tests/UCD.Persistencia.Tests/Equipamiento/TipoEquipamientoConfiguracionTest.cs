using Microsoft.EntityFrameworkCore;
using UCD.Dominio.Equipamiento;

namespace UCD.Persistencia.Tests.Equipamiento;

[TestClass]
public class TipoEquipamientoConfiguracionTest
{
    private const int LargoMaximoNombre = 80;
    private const int LargoMaximoDescripcion = 300;

    [TestMethod]
    [DataRow(nameof(TipoEquipamiento.Nombre), TipoEquipamiento.LargoMaximoNombre)]
    [DataRow(nameof(TipoEquipamiento.Descripcion), TipoEquipamiento.LargoMaximoDescripcion)]
    public void Propiedad_EnElModelo_TieneSuLargoMaximo(string propiedad, int largoMaximo)
    {
        using var contexto = ContextoEnMemoria.Crear();
        var entidad = contexto.Model.FindEntityType(typeof(TipoEquipamiento))!;

        Assert.AreEqual(largoMaximo, entidad.FindProperty(propiedad)!.GetMaxLength());
    }

    [TestMethod]
    public void RelacionConUnidades_EnElModelo_EsObligatoria()
    {
        using var contexto = ContextoEnMemoria.Crear();
        var unidad = contexto.Model.FindEntityType(typeof(UnidadFisica))!;

        var claveAlTipo = unidad.GetForeignKeys().Single(clave => clave.PrincipalEntityType.ClrType == typeof(TipoEquipamiento));

        Assert.IsTrue(claveAlTipo.IsRequired);
    }
}
