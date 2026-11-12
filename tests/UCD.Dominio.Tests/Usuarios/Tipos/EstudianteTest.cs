using UCD.Dominio.Usuarios.Tipos;

namespace UCD.Dominio.Tests.Usuarios.Tipos;

[TestClass]
public class EstudianteTest
{
    private const int MaxUnidadesValido = 10;
    private const int MaxPrestamosValido = 5;

    private Estudiante estudiante = null!;

    [TestInitialize]
    public void Inicializar()
    {
        estudiante = new Estudiante();
    }

    [TestMethod]
    public void TienePermiso_SolicitarPrestamo_DevuelveTrue()
    {
        var tienePermiso = estudiante.TienePermiso(Permiso.SolicitarPrestamo);

        Assert.IsTrue(tienePermiso);
    }

    [TestMethod]
    public void MaxUnidadesPorCatalogo_Estudiante_Es2()
    {
        var maxUnidades = estudiante.MaxUnidadesPorCatalogo;

        Assert.AreEqual(2, maxUnidades);
    }

    [TestMethod]
    public void MaxPrestamosConcurrentes_Estudiante_Es2()
    {
        var maxPrestamos = estudiante.MaxPrestamosConcurrentes;

        Assert.AreEqual(2, maxPrestamos);
    }

    [TestMethod]
    public void TienePermiso_ConsultarCatalogo_DevuelveTrue()
    {
        var tienePermiso = estudiante.TienePermiso(Permiso.ConsultarCatalogo);

        Assert.IsTrue(tienePermiso);
    }

    [TestMethod]
    public void TienePermiso_ConsultarEquipamientoDisponible_DevuelveTrue()
    {
        var tienePermiso = estudiante.TienePermiso(Permiso.ConsultarEquipamientoDisponible);

        Assert.IsTrue(tienePermiso);
    }

    [TestMethod]
    public void TienePermiso_RealizarDevolucion_DevuelveTrue()
    {
        var tienePermiso = estudiante.TienePermiso(Permiso.RealizarDevolucion);

        Assert.IsTrue(tienePermiso);
    }

    [TestMethod]
    public void TienePermiso_ConsultarSolicitudesPropias_DevuelveTrue()
    {
        var tienePermiso = estudiante.TienePermiso(Permiso.ConsultarSolicitudesPropias);

        Assert.IsTrue(tienePermiso);
    }

    [TestMethod]
    public void TienePermiso_ConsultarHistorico_DevuelveFalse()
    {
        var tienePermiso = estudiante.TienePermiso(Permiso.ConsultarHistorico);

        Assert.IsFalse(tienePermiso);
    }

    [TestMethod]
    public void TienePermiso_AprobarPrestamo_DevuelveFalse()
    {
        var tienePermiso = estudiante.TienePermiso(Permiso.AprobarPrestamo);

        Assert.IsFalse(tienePermiso);
    }

    [TestMethod]
    public void TienePermiso_ConsultarInventario_DevuelveFalse()
    {
        var tienePermiso = estudiante.TienePermiso(Permiso.ConsultarInventario);

        Assert.IsFalse(tienePermiso);
    }

    [TestMethod]
    public void ActualizarTopes_EstudianteConTopesValidos_GuardaElMaximoDeUnidades()
    {
        estudiante.ActualizarTopes(MaxUnidadesValido, MaxPrestamosValido);

        Assert.AreEqual(MaxUnidadesValido, estudiante.MaxUnidadesPorCatalogo);
    }
}
