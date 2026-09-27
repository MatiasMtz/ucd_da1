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

    [TestMethod]
    public void MaxUnidadesPorPrestamo_SinPermisos_Es0()
    {
        var sinPermisos = new SinPermisos();

        var maxUnidades = sinPermisos.MaxUnidadesPorPrestamo;

        Assert.AreEqual(0, maxUnidades);
    }

    [TestMethod]
    public void MaxPrestamosConcurrentes_SinPermisos_Es0()
    {
        var sinPermisos = new SinPermisos();

        var maxPrestamos = sinPermisos.MaxPrestamosConcurrentes;

        Assert.AreEqual(0, maxPrestamos);
    }
}
