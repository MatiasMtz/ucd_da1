using UCD.Dominio.Excepciones;
using UCD.Dominio.Usuarios.Tipos;

namespace UCD.Dominio.Tests.Usuarios.Tipos;

[TestClass]
public class AdministradorTest
{
    private const int MaxUnidadesValido = 10;
    private const int MaxPrestamosValido = 5;

    private Administrador administrador = null!;

    [TestInitialize]
    public void Inicializar()
    {
        administrador = new Administrador();
    }

    [TestMethod]
    public void TienePermiso_CualquierPermiso_DevuelveTrue()
    {
        foreach (var permiso in Enum.GetValues<Permiso>())
        {
            Assert.IsTrue(administrador.TienePermiso(permiso));
        }
    }

    [TestMethod]
    public void MaxUnidadesPorCatalogo_Administrador_NoTieneLimite()
    {
        var maxUnidades = administrador.MaxUnidadesPorCatalogo;

        Assert.AreEqual(int.MaxValue, maxUnidades);
    }

    [TestMethod]
    public void MaxPrestamosConcurrentes_Administrador_NoTieneLimite()
    {
        var maxPrestamos = administrador.MaxPrestamosConcurrentes;

        Assert.AreEqual(int.MaxValue, maxPrestamos);
    }

    [TestMethod]
    public void ActualizarTopes_Administrador_LanzaTopesNoConfigurablesExcepcion()
    {
        Assert.ThrowsExactly<TopesNoConfigurablesExcepcion>(
            () => administrador.ActualizarTopes(MaxUnidadesValido, MaxPrestamosValido));
    }
}
