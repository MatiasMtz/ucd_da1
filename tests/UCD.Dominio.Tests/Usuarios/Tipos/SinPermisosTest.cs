using UCD.Dominio.Usuarios.Tipos;

namespace UCD.Dominio.Tests.Usuarios.Tipos;

[TestClass]
public class SinPermisosTest
{
    [TestMethod]
    public void TienePermiso_CualquierPermiso_DevuelveFalse()
    {
        var sinPermisos = new SinPermisos();

        foreach (var permiso in Enum.GetValues<Permiso>())
        {
            Assert.IsFalse(sinPermisos.TienePermiso(permiso));
        }
    }
}
