using Microsoft.EntityFrameworkCore;

namespace UCD.Persistencia.Tests;

[TestClass]
public class ContextoUCDTest
{
    [TestMethod]
    public void Constructor_OpcionesEnMemoria_UsaProveedorEnMemoria()
    {
        using var contexto = ContextoEnMemoria.Crear();

        Assert.IsTrue(contexto.Database.IsInMemory());
    }
}