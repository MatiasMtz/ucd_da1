using UCD.Dominio.Usuarios;

namespace UCD.Dominio.Tests;

[TestClass]
public class UsuarioTest
{
    [TestMethod]
    public void Constructor_DatosValidos_AsignaDni()
    {
        var dniEsperado = "12345678";

        var usuario = new Usuario(dniEsperado, "Juan", "Pérez", "juan@ucd.edu.uy", "Clave1234");

        Assert.AreEqual(dniEsperado, usuario.Dni);
    }

    [TestMethod]
    public void Constructor_DatosValidos_AsignaNombre()
    {
        var nombreEsperado = "Juan";

        var usuario = new Usuario("12345678", nombreEsperado, "Pérez", "juan@ucd.edu.uy", "Clave1234");

        Assert.AreEqual(nombreEsperado, usuario.Nombre);
    }
}
