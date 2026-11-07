using Microsoft.EntityFrameworkCore;
using UCD.Dominio.Equipamiento;

namespace UCD.Persistencia.Tests.Equipamiento;

[TestClass]
public class TipoEquipamientoConfiguracionTest
{
    private const int LargoMaximoNombre = 80;
    private const int LargoMaximoDescripcion = 300;

    [TestMethod]
    public void Textos_EnElModelo_TienenLosLargosMaximosDelDominio()
    {
        using var contexto = ContextoEnMemoria.Crear();
        var tipo = contexto.Model.FindEntityType(typeof(TipoEquipamiento))!;

        var nombre = tipo.FindProperty(nameof(TipoEquipamiento.Nombre))!;
        var descripcion = tipo.FindProperty(nameof(TipoEquipamiento.Descripcion))!;

        Assert.AreEqual(LargoMaximoNombre, nombre.GetMaxLength());
        Assert.AreEqual(LargoMaximoDescripcion, descripcion.GetMaxLength());
    }
}
