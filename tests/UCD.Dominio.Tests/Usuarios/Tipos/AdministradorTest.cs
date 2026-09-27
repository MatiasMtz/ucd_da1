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
}
