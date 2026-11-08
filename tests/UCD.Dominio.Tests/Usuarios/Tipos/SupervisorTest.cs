using UCD.Dominio.Excepciones;
using UCD.Dominio.Usuarios.Tipos;

namespace UCD.Dominio.Tests.Usuarios.Tipos;

[TestClass]
public class SupervisorTest
{
    private const int MaxUnidadesValido = 10;
    private const int MaxPrestamosValido = 5;

    private Supervisor supervisor = null!;

    [TestInitialize]
    public void Inicializar()
    {
        supervisor = new Supervisor();
    }

    [TestMethod]
    public void TienePermiso_AprobarPrestamo_DevuelveTrue()
    {
        var tienePermiso = supervisor.TienePermiso(Permiso.AprobarPrestamo);

        Assert.IsTrue(tienePermiso);
    }

    [TestMethod]
    public void TienePermiso_SolicitarPrestamo_DevuelveFalse()
    {
        var tienePermiso = supervisor.TienePermiso(Permiso.SolicitarPrestamo);

        Assert.IsFalse(tienePermiso);
    }

    [TestMethod]
    public void MaxUnidadesPorCatalogo_Supervisor_Es0()
    {
        var maxUnidades = supervisor.MaxUnidadesPorCatalogo;

        Assert.AreEqual(0, maxUnidades);
    }

    [TestMethod]
    public void MaxPrestamosConcurrentes_Supervisor_Es0()
    {
        var maxPrestamos = supervisor.MaxPrestamosConcurrentes;

        Assert.AreEqual(0, maxPrestamos);
    }

    [TestMethod]
    public void TienePermiso_GestionarTiposEquipamiento_DevuelveTrue()
    {
        var tienePermiso = supervisor.TienePermiso(Permiso.GestionarTiposEquipamiento);

        Assert.IsTrue(tienePermiso);
    }

    [TestMethod]
    public void TienePermiso_GestionarUnidadesFisicas_DevuelveTrue()
    {
        var tienePermiso = supervisor.TienePermiso(Permiso.GestionarUnidadesFisicas);

        Assert.IsTrue(tienePermiso);
    }

    [TestMethod]
    public void TienePermiso_RegistrarDevolucion_DevuelveTrue()
    {
        var tienePermiso = supervisor.TienePermiso(Permiso.RegistrarDevolucion);

        Assert.IsTrue(tienePermiso);
    }

    [TestMethod]
    public void TienePermiso_ConsultarEstadoPrestamos_DevuelveTrue()
    {
        var tienePermiso = supervisor.TienePermiso(Permiso.ConsultarEstadoPrestamos);

        Assert.IsTrue(tienePermiso);
    }

    [TestMethod]
    public void TienePermiso_ConsultarHistorico_DevuelveTrue()
    {
        var tienePermiso = supervisor.TienePermiso(Permiso.ConsultarHistorico);

        Assert.IsTrue(tienePermiso);
    }

    [TestMethod]
    public void TienePermiso_GestionarUsuarios_DevuelveFalse()
    {
        var tienePermiso = supervisor.TienePermiso(Permiso.GestionarUsuarios);

        Assert.IsFalse(tienePermiso);
    }

    [TestMethod]
    public void TienePermiso_ConsultarInventario_DevuelveTrue()
    {
        var tienePermiso = supervisor.TienePermiso(Permiso.ConsultarInventario);

        Assert.IsTrue(tienePermiso);
    }

    [TestMethod]
    public void TienePermiso_ConsultarCatalogo_DevuelveTrue()
    {
        var tienePermiso = supervisor.TienePermiso(Permiso.ConsultarCatalogo);

        Assert.IsTrue(tienePermiso);
    }

    [TestMethod]
    public void ActualizarTopes_Supervisor_LanzaTopesNoConfigurablesExcepcion()
    {
        Assert.ThrowsExactly<TopesNoConfigurablesExcepcion>(
            () => supervisor.ActualizarTopes(MaxUnidadesValido, MaxPrestamosValido));
    }

    [TestMethod]
    public void TienePermiso_GestionarCatalogos_DevuelveTrue()
    {
        var tienePermiso = supervisor.TienePermiso(Permiso.GestionarCatalogos);

        Assert.IsTrue(tienePermiso);
    }

    [TestMethod]
    public void TienePermiso_ExportarHistorico_DevuelveTrue()
    {
        var tienePermiso = supervisor.TienePermiso(Permiso.ExportarHistorico);

        Assert.IsTrue(tienePermiso);
    }

    [TestMethod]
    public void TienePermiso_ConsultarLogAuditoria_DevuelveFalse()
    {
        var tienePermiso = supervisor.TienePermiso(Permiso.ConsultarLogAuditoria);

        Assert.IsFalse(tienePermiso);
    }

    [TestMethod]
    public void TienePermiso_ModificarTiposUsuario_DevuelveFalse()
    {
        var tienePermiso = supervisor.TienePermiso(Permiso.ModificarTiposUsuario);

        Assert.IsFalse(tienePermiso);
    }
}
