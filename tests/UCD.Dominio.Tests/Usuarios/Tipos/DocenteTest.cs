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

    [TestMethod]
    public void TienePermiso_GestionarUsuarios_DevuelveFalse()
    {
        var docente = new Docente();

        var tienePermiso = docente.TienePermiso(Permiso.GestionarUsuarios);

        Assert.IsFalse(tienePermiso);
    }

    [TestMethod]
    public void TienePermiso_ConsultarCatalogo_DevuelveTrue()
    {
        var docente = new Docente();

        var tienePermiso = docente.TienePermiso(Permiso.ConsultarCatalogo);

        Assert.IsTrue(tienePermiso);
    }

    [TestMethod]
    public void MaxUnidadesPorPrestamo_Docente_Es40()
    {
        var docente = new Docente();

        var maxUnidades = docente.MaxUnidadesPorPrestamo;

        Assert.AreEqual(40, maxUnidades);
    }

    [TestMethod]
    public void MaxPrestamosConcurrentes_Docente_Es3()
    {
        var docente = new Docente();

        var maxPrestamos = docente.MaxPrestamosConcurrentes;

        Assert.AreEqual(3, maxPrestamos);
    }

    [TestMethod]
    public void TienePermiso_ConsultarEquipamientoDisponible_DevuelveTrue()
    {
        var docente = new Docente();

        var tienePermiso = docente.TienePermiso(Permiso.ConsultarEquipamientoDisponible);

        Assert.IsTrue(tienePermiso);
    }

    [TestMethod]
    public void TienePermiso_RealizarDevolucion_DevuelveTrue()
    {
        var docente = new Docente();

        var tienePermiso = docente.TienePermiso(Permiso.RealizarDevolucion);

        Assert.IsTrue(tienePermiso);
    }

    [TestMethod]
    public void TienePermiso_ConsultarSolicitudesPropias_DevuelveTrue()
    {
        var docente = new Docente();

        var tienePermiso = docente.TienePermiso(Permiso.ConsultarSolicitudesPropias);

        Assert.IsTrue(tienePermiso);
    }

    [TestMethod]
    public void TienePermiso_ConsultarHistorico_DevuelveTrue()
    {
        var docente = new Docente();

        var tienePermiso = docente.TienePermiso(Permiso.ConsultarHistorico);

        Assert.IsTrue(tienePermiso);
    }

    [TestMethod]
    public void TienePermiso_AprobarPrestamo_DevuelveFalse()
    {
        var docente = new Docente();

        var tienePermiso = docente.TienePermiso(Permiso.AprobarPrestamo);

        Assert.IsFalse(tienePermiso);
    }
}
