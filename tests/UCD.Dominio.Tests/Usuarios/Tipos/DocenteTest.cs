using UCD.Dominio.Usuarios.Tipos;

namespace UCD.Dominio.Tests.Usuarios.Tipos;

[TestClass]
public class DocenteTest
{
    private Docente docente = null!;

    [TestInitialize]
    public void Inicializar()
    {
        docente = new Docente();
    }

    [TestMethod]
    public void TienePermiso_SolicitarPrestamo_DevuelveTrue()
    {
        var tienePermiso = docente.TienePermiso(Permiso.SolicitarPrestamo);

        Assert.IsTrue(tienePermiso);
    }

    [TestMethod]
    public void TienePermiso_GestionarUsuarios_DevuelveFalse()
    {
        var tienePermiso = docente.TienePermiso(Permiso.GestionarUsuarios);

        Assert.IsFalse(tienePermiso);
    }

    [TestMethod]
    public void TienePermiso_ConsultarCatalogo_DevuelveTrue()
    {
        var tienePermiso = docente.TienePermiso(Permiso.ConsultarCatalogo);

        Assert.IsTrue(tienePermiso);
    }

    [TestMethod]
    public void MaxUnidadesPorPrestamo_Docente_Es40()
    {
        var maxUnidades = docente.MaxUnidadesPorPrestamo;

        Assert.AreEqual(40, maxUnidades);
    }

    [TestMethod]
    public void MaxPrestamosConcurrentes_Docente_Es3()
    {
        var maxPrestamos = docente.MaxPrestamosConcurrentes;

        Assert.AreEqual(3, maxPrestamos);
    }

    [TestMethod]
    public void TienePermiso_ConsultarEquipamientoDisponible_DevuelveTrue()
    {
        var tienePermiso = docente.TienePermiso(Permiso.ConsultarEquipamientoDisponible);

        Assert.IsTrue(tienePermiso);
    }

    [TestMethod]
    public void TienePermiso_RealizarDevolucion_DevuelveTrue()
    {
        var tienePermiso = docente.TienePermiso(Permiso.RealizarDevolucion);

        Assert.IsTrue(tienePermiso);
    }

    [TestMethod]
    public void TienePermiso_ConsultarSolicitudesPropias_DevuelveTrue()
    {
        var tienePermiso = docente.TienePermiso(Permiso.ConsultarSolicitudesPropias);

        Assert.IsTrue(tienePermiso);
    }

    [TestMethod]
    public void TienePermiso_ConsultarHistorico_DevuelveTrue()
    {
        var tienePermiso = docente.TienePermiso(Permiso.ConsultarHistorico);

        Assert.IsTrue(tienePermiso);
    }

    [TestMethod]
    public void TienePermiso_AprobarPrestamo_DevuelveFalse()
    {
        var tienePermiso = docente.TienePermiso(Permiso.AprobarPrestamo);

        Assert.IsFalse(tienePermiso);
    }

    [TestMethod]
    public void TienePermiso_ConsultarInventario_DevuelveFalse()
    {
        var tienePermiso = docente.TienePermiso(Permiso.ConsultarInventario);

        Assert.IsFalse(tienePermiso);
    }
}
