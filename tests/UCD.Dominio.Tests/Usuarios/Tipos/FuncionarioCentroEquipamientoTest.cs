using UCD.Dominio.Usuarios.Tipos;

namespace UCD.Dominio.Tests.Usuarios.Tipos;

[TestClass]
public class FuncionarioCentroEquipamientoTest
{
    [TestMethod]
    public void TienePermiso_GestionarUnidadesFisicas_DevuelveTrue()
    {
        var funcionario = new FuncionarioCentroEquipamiento();

        var tienePermiso = funcionario.TienePermiso(Permiso.GestionarUnidadesFisicas);

        Assert.IsTrue(tienePermiso);
    }
}
