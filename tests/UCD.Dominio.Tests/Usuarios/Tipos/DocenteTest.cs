using UCD.Dominio.Usuarios.Tipos;

namespace UCD.Dominio.Tests.Usuarios.Tipos;

[TestClass]
public class DocenteTest
{
    [TestMethod]
    public void TienePermiso_SolicitarPrestamo_DevuelveTrue()
    {
        var docente = new Docente();

        var tienePermiso = docente.TienePermiso(Permiso.SolicitarPrestamo);

        Assert.IsTrue(tienePermiso);
    }
}
