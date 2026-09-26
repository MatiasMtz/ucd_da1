using UCD.Dominio.Excepciones;
using UCD.Dominio.Equipamiento;

namespace UCD.Dominio.Tests.Equipamiento;

[TestClass]
public class CatalogoTest
{
    private const string NombreValido = "Equipamiento UCD";
    
    [TestMethod]
    public void Constructor_DatosValidos_AsignaNombre()
    {
        Catalogo nuevoCatalogo = new Catalogo
        {
            Nombre = NombreValido
        };
        
        Assert.AreEqual(NombreValido, nuevoCatalogo.Nombre);
    }
}