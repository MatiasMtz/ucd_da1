using UCD.Dominio.Excepciones;
using UCD.Dominio.Usuarios.Tipos;

namespace UCD.Dominio.Tests.Usuarios.Tipos;

[TestClass]
public class SinPermisosTest
{
    private const int MaxUnidadesValido = 10;
    private const int MaxPrestamosValido = 5;

    private SinPermisos sinPermisos = null!;

    [TestInitialize]
    public void Inicializar()
    {
        sinPermisos = new SinPermisos();
    }

    [TestMethod]
    public void TienePermiso_CualquierPermiso_DevuelveFalse()
    {
        foreach (var permiso in Enum.GetValues<Permiso>())
        {
            Assert.IsFalse(sinPermisos.TienePermiso(permiso));
        }
    }

    [TestMethod]
    public void MaxUnidadesPorCatalogo_SinPermisos_Es0()
    {
        var maxUnidades = sinPermisos.MaxUnidadesPorCatalogo;

        Assert.AreEqual(0, maxUnidades);
    }

    [TestMethod]
    public void MaxPrestamosConcurrentes_SinPermisos_Es0()
    {
        var maxPrestamos = sinPermisos.MaxPrestamosConcurrentes;

        Assert.AreEqual(0, maxPrestamos);
    }

    [TestMethod]
    public void ActualizarTopes_SinPermisos_LanzaTopesNoConfigurablesExcepcion()
    {
        Assert.ThrowsExactly<TopesNoConfigurablesExcepcion>(
            () => sinPermisos.ActualizarTopes(MaxUnidadesValido, MaxPrestamosValido));
    }
}
