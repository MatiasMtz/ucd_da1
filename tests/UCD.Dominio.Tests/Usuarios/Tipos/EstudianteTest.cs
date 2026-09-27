using UCD.Dominio.Usuarios.Tipos;

namespace UCD.Dominio.Tests.Usuarios.Tipos;

[TestClass]
public class EstudianteTest
{
    [TestMethod]
    public void TienePermiso_SolicitarPrestamo_DevuelveTrue()
    {
        var estudiante = new Estudiante();

        var tienePermiso = estudiante.TienePermiso(Permiso.SolicitarPrestamo);

        Assert.IsTrue(tienePermiso);
    }
}
