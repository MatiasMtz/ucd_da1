using UCD.Dominio.Equipamiento;

namespace UCD.Persistencia.Tests.Equipamiento;

[TestClass]
public class CatalogoConfiguracionTest
{
    private const string NombreValido = "Electrónica";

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
}
