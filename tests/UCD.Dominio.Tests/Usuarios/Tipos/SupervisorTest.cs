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

    [TestMethod]
    public void TienePermiso_SolicitarPrestamo_DevuelveFalse()
    {
        var supervisor = new Supervisor();

        var tienePermiso = supervisor.TienePermiso(Permiso.SolicitarPrestamo);

        Assert.IsFalse(tienePermiso);
    }

    [TestMethod]
    public void MaxUnidadesPorPrestamo_Supervisor_Es0()
    {
        var supervisor = new Supervisor();

        var maxUnidades = supervisor.MaxUnidadesPorPrestamo;

        Assert.AreEqual(0, maxUnidades);
    }

    [TestMethod]
    public void MaxPrestamosConcurrentes_Supervisor_Es0()
    {
        var supervisor = new Supervisor();

        var maxPrestamos = supervisor.MaxPrestamosConcurrentes;

        Assert.AreEqual(0, maxPrestamos);
    }

    [TestMethod]
    public void TienePermiso_GestionarTiposEquipamiento_DevuelveTrue()
    {
        var supervisor = new Supervisor();

        var tienePermiso = supervisor.TienePermiso(Permiso.GestionarTiposEquipamiento);

        Assert.IsTrue(tienePermiso);
    }

    [TestMethod]
    public void TienePermiso_GestionarUnidadesFisicas_DevuelveTrue()
    {
        var supervisor = new Supervisor();

        var tienePermiso = supervisor.TienePermiso(Permiso.GestionarUnidadesFisicas);

        Assert.IsTrue(tienePermiso);
    }

    [TestMethod]
    public void TienePermiso_RegistrarDevolucion_DevuelveTrue()
    {
        var supervisor = new Supervisor();

        var tienePermiso = supervisor.TienePermiso(Permiso.RegistrarDevolucion);

        Assert.IsTrue(tienePermiso);
    }

    [TestMethod]
    public void TienePermiso_ConsultarEstadoPrestamos_DevuelveTrue()
    {
        var supervisor = new Supervisor();

        var tienePermiso = supervisor.TienePermiso(Permiso.ConsultarEstadoPrestamos);

        Assert.IsTrue(tienePermiso);
    }

    [TestMethod]
    public void TienePermiso_ConsultarHistorico_DevuelveTrue()
    {
        var supervisor = new Supervisor();

        var tienePermiso = supervisor.TienePermiso(Permiso.ConsultarHistorico);

        Assert.IsTrue(tienePermiso);
    }

    [TestMethod]
    public void TienePermiso_GestionarUsuarios_DevuelveFalse()
    {
        var supervisor = new Supervisor();

        var tienePermiso = supervisor.TienePermiso(Permiso.GestionarUsuarios);

        Assert.IsFalse(tienePermiso);
    }
}
