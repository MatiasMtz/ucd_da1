using UCD.Dominio.Usuarios.Tipos;

namespace UCD.Dominio.Tests.Usuarios.Tipos;

[TestClass]
public class AdministradorTest
{
    [TestMethod]
    public void TienePermiso_CualquierPermiso_DevuelveTrue()
    {
        var administrador = new Administrador();

        foreach (var permiso in Enum.GetValues<Permiso>())
        {
            Assert.IsTrue(administrador.TienePermiso(permiso));
        }
    }

    [TestMethod]
    public void MaxUnidadesPorPrestamo_Administrador_Es0()
    {
        var administrador = new Administrador();

        var maxUnidades = administrador.MaxUnidadesPorPrestamo;

        Assert.AreEqual(0, maxUnidades);
    }

    [TestMethod]
    public void MaxPrestamosConcurrentes_Administrador_Es0()
    {
        var administrador = new Administrador();

        var maxPrestamos = administrador.MaxPrestamosConcurrentes;

        Assert.AreEqual(0, maxPrestamos);
    }
}
