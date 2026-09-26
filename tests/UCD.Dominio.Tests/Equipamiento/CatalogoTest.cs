using UCD.Dominio.Excepciones;
using UCD.Dominio.Equipamiento;

namespace UCD.Dominio.Tests.Equipamiento;

[TestClass]
public class CatalogoTest
{
    private const string NombreValido = "Equipamiento UCD";
    
    private static Catalogo CrearCatalogoValido()
    {
        Catalogo nuevoCatalogo = new Catalogo
        {
            Nombre = NombreValido
        };
        return nuevoCatalogo;
    }
    
    [TestMethod]
    public void Constructor_DatosValidos_AsignaNombre()
    {
        var nuevoCatalogo = CrearCatalogoValido();
        Assert.AreEqual(NombreValido, nuevoCatalogo.Nombre);
    }

    [TestMethod]
    public void Nombre_De2Caracteres_LanzaDatosInvalidosExcepcion()
    {
        var nuevoCatalogo = CrearCatalogoValido();
        var nombreInvalido = "TT";
        
        Assert.ThrowsExactly<DatosInvalidosExcepcion>(() => nuevoCatalogo.Nombre = nombreInvalido);
    }
    
    [TestMethod]
    public void Nombre_De81Caracteres_LanzaDatosInvalidosExcepcion()
    {
        var nuevoCatalogo = CrearCatalogoValido();
        var nombreInvalido = new string('T', 81);
        
        Assert.ThrowsExactly<DatosInvalidosExcepcion>(() => nuevoCatalogo.Nombre = nombreInvalido);
    }
    
    [TestMethod]
    public void Nombre_Nulo_LanzaDatosInvalidosExcepcion()
    {
        var nuevoCatalogo = CrearCatalogoValido();
        Assert.ThrowsExactly<DatosInvalidosExcepcion>(() => nuevoCatalogo.Nombre = null!);
    }
}