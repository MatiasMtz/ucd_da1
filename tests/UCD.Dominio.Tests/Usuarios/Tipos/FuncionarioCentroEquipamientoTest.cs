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

    [TestMethod]
    public void TienePermiso_SolicitarPrestamo_DevuelveFalse()
    {
        var funcionario = new FuncionarioCentroEquipamiento();

        var tienePermiso = funcionario.TienePermiso(Permiso.SolicitarPrestamo);

        Assert.IsFalse(tienePermiso);
    }

    [TestMethod]
    public void MaxUnidadesPorPrestamo_FuncionarioCentroEquipamiento_Es0()
    {
        var funcionario = new FuncionarioCentroEquipamiento();

        var maxUnidades = funcionario.MaxUnidadesPorPrestamo;

        Assert.AreEqual(0, maxUnidades);
    }

    [TestMethod]
    public void MaxPrestamosConcurrentes_FuncionarioCentroEquipamiento_Es0()
    {
        var funcionario = new FuncionarioCentroEquipamiento();

        var maxPrestamos = funcionario.MaxPrestamosConcurrentes;

        Assert.AreEqual(0, maxPrestamos);
    }

    [TestMethod]
    public void TienePermiso_ConsultarCatalogo_DevuelveTrue()
    {
        var funcionario = new FuncionarioCentroEquipamiento();

        var tienePermiso = funcionario.TienePermiso(Permiso.ConsultarCatalogo);

        Assert.IsTrue(tienePermiso);
    }

    [TestMethod]
    public void TienePermiso_RealizarPrestamo_DevuelveTrue()
    {
        var funcionario = new FuncionarioCentroEquipamiento();

        var tienePermiso = funcionario.TienePermiso(Permiso.RealizarPrestamo);

        Assert.IsTrue(tienePermiso);
    }

    [TestMethod]
    public void TienePermiso_RegistrarDevolucion_DevuelveTrue()
    {
        var funcionario = new FuncionarioCentroEquipamiento();

        var tienePermiso = funcionario.TienePermiso(Permiso.RegistrarDevolucion);

        Assert.IsTrue(tienePermiso);
    }

    [TestMethod]
    public void TienePermiso_AprobarPrestamo_DevuelveFalse()
    {
        var funcionario = new FuncionarioCentroEquipamiento();

        var tienePermiso = funcionario.TienePermiso(Permiso.AprobarPrestamo);

        Assert.IsFalse(tienePermiso);
    }

    [TestMethod]
    public void TienePermiso_GestionarTiposEquipamiento_DevuelveFalse()
    {
        var funcionario = new FuncionarioCentroEquipamiento();

        var tienePermiso = funcionario.TienePermiso(Permiso.GestionarTiposEquipamiento);

        Assert.IsFalse(tienePermiso);
    }
}
