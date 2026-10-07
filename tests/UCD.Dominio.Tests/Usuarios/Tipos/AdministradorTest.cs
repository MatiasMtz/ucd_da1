using UCD.Dominio.Usuarios.Tipos;

namespace UCD.Dominio.Tests.Usuarios.Tipos;

[TestClass]
public class AdministradorTest
{
    private Administrador administrador = null!;

    [TestInitialize]
    public void Inicializar()
    {
        administrador = new Administrador();
    }

    [TestMethod]
    public void TienePermiso_CualquierPermiso_DevuelveTrue()
    {
        foreach (var permiso in Enum.GetValues<Permiso>())
        {
            Assert.IsTrue(administrador.TienePermiso(permiso));
        }
    }

    [TestMethod]
    public void MaxUnidadesPorPrestamo_Administrador_NoTieneLimite()
    {
        var maxUnidades = administrador.MaxUnidadesPorPrestamo;

        Assert.AreEqual(int.MaxValue, maxUnidades);
    }

    [TestMethod]
    public void MaxPrestamosConcurrentes_Administrador_NoTieneLimite()
    {
        var maxPrestamos = administrador.MaxPrestamosConcurrentes;

        Assert.AreEqual(int.MaxValue, maxPrestamos);
    }
}
