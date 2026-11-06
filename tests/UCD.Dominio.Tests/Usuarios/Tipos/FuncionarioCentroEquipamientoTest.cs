using UCD.Dominio.Excepciones;
using UCD.Dominio.Usuarios.Tipos;

namespace UCD.Dominio.Tests.Usuarios.Tipos;

[TestClass]
public class FuncionarioCentroEquipamientoTest
{
    private const int MaxUnidadesValido = 10;
    private const int MaxPrestamosValido = 5;

    private FuncionarioCentroEquipamiento funcionario = null!;

    [TestInitialize]
    public void Inicializar()
    {
        funcionario = new FuncionarioCentroEquipamiento();
    }

    [TestMethod]
    public void TienePermiso_GestionarUnidadesFisicas_DevuelveTrue()
    {
        var tienePermiso = funcionario.TienePermiso(Permiso.GestionarUnidadesFisicas);

        Assert.IsTrue(tienePermiso);
    }

    [TestMethod]
    public void TienePermiso_SolicitarPrestamo_DevuelveFalse()
    {
        var tienePermiso = funcionario.TienePermiso(Permiso.SolicitarPrestamo);

        Assert.IsFalse(tienePermiso);
    }

    [TestMethod]
    public void MaxUnidadesPorCatalogo_FuncionarioCentroEquipamiento_Es0()
    {
        var maxUnidades = funcionario.MaxUnidadesPorCatalogo;

        Assert.AreEqual(0, maxUnidades);
    }

    [TestMethod]
    public void MaxPrestamosConcurrentes_FuncionarioCentroEquipamiento_Es0()
    {
        var maxPrestamos = funcionario.MaxPrestamosConcurrentes;

        Assert.AreEqual(0, maxPrestamos);
    }

    [TestMethod]
    public void TienePermiso_ConsultarCatalogo_DevuelveTrue()
    {
        var tienePermiso = funcionario.TienePermiso(Permiso.ConsultarCatalogo);

        Assert.IsTrue(tienePermiso);
    }

    [TestMethod]
    public void TienePermiso_RealizarPrestamo_DevuelveTrue()
    {
        var tienePermiso = funcionario.TienePermiso(Permiso.RealizarPrestamo);

        Assert.IsTrue(tienePermiso);
    }

    [TestMethod]
    public void TienePermiso_RegistrarDevolucion_DevuelveTrue()
    {
        var tienePermiso = funcionario.TienePermiso(Permiso.RegistrarDevolucion);

        Assert.IsTrue(tienePermiso);
    }

    [TestMethod]
    public void TienePermiso_AprobarPrestamo_DevuelveFalse()
    {
        var tienePermiso = funcionario.TienePermiso(Permiso.AprobarPrestamo);

        Assert.IsFalse(tienePermiso);
    }

    [TestMethod]
    public void TienePermiso_GestionarTiposEquipamiento_DevuelveFalse()
    {
        var tienePermiso = funcionario.TienePermiso(Permiso.GestionarTiposEquipamiento);

        Assert.IsFalse(tienePermiso);
    }

    [TestMethod]
    public void TienePermiso_ConsultarInventario_DevuelveTrue()
    {
        var tienePermiso = funcionario.TienePermiso(Permiso.ConsultarInventario);

        Assert.IsTrue(tienePermiso);
    }

    [TestMethod]
    public void ActualizarTopes_FuncionarioCentroEquipamiento_LanzaTopesNoConfigurablesExcepcion()
    {
        Assert.ThrowsExactly<TopesNoConfigurablesExcepcion>(
            () => funcionario.ActualizarTopes(MaxUnidadesValido, MaxPrestamosValido));
    }
}
