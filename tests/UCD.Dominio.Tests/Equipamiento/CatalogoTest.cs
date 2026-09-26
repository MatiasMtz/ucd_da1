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
    
    [TestMethod]
    public void Nombre_De2Caracteres_LanzaDatosInvalidosExcepcion()
    {
        Catalogo nuevoCatalogo = new Catalogo
        {
            Nombre = NombreValido
        };
        var nombreInvalido = "TT";
        
        Assert.ThrowsExactly<DatosInvalidosExcepcion>(() => nuevoCatalogo.Nombre = nombreInvalido);
    }
    
    [TestMethod]
    public void Nombre_De81Caracteres_LanzaDatosInvalidosExcepcion()
    {
        Catalogo nuevoCatalogo = new Catalogo
        {
            Nombre = NombreValido
        };
        var nombreInvalido = new string('T', 81);
        
        Assert.ThrowsExactly<DatosInvalidosExcepcion>(() => nuevoCatalogo.Nombre = nombreInvalido);
    }
    
    [TestMethod]
    public void Nombre_Nulo_LanzaDatosInvalidosExcepcion()
    {
        Catalogo nuevoCatalogo = new Catalogo
        {
            Nombre = NombreValido
        };
        
        Assert.ThrowsExactly<DatosInvalidosExcepcion>(() => nuevoCatalogo.Nombre = null!);
    }
}