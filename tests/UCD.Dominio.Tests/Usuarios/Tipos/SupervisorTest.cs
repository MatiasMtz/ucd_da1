using UCD.Dominio.Usuarios.Tipos;

namespace UCD.Dominio.Tests.Usuarios.Tipos;

[TestClass]
public class SupervisorTest
{
    [TestMethod]
    public void TienePermiso_AprobarPrestamo_DevuelveTrue()
    {
        var supervisor = new Supervisor();

        var tienePermiso = supervisor.TienePermiso(Permiso.AprobarPrestamo);

        Assert.IsTrue(tienePermiso);
    }
}
