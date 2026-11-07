using UCD.Dominio.Excepciones;
using UCD.Dominio.Usuarios.Tipos;

namespace UCD.Dominio.Tests.Usuarios.Tipos;

[TestClass]
public class TipoUsuarioTest
{
    private const string DescripcionValida = "Personal docente que solicita equipamiento para sus clases";
    private const int MaxUnidadesValido = 10;
    private const int MaxPrestamosValido = 5;

    private TipoUsuario docente = null!;

    [TestInitialize]
    public void Inicializar()
    {
        docente = new Docente();
    }

    [TestMethod]
    public void ActualizarDescripcion_DescripcionValida_GuardaLaDescripcion()
    {
        docente.ActualizarDescripcion(DescripcionValida);

        Assert.AreEqual(DescripcionValida, docente.Descripcion);
    }

    [TestMethod]
    public void ActualizarDescripcion_DescripcionNula_LanzaDescripcionTipoUsuarioInvalidaExcepcion()
    {
        Assert.ThrowsExactly<DescripcionTipoUsuarioInvalidaExcepcion>(() => docente.ActualizarDescripcion(null!));
    }

    [TestMethod]
    public void ActualizarDescripcion_DescripcionSoloEspacios_LanzaDescripcionTipoUsuarioInvalidaExcepcion()
    {
        Assert.ThrowsExactly<DescripcionTipoUsuarioInvalidaExcepcion>(() => docente.ActualizarDescripcion("   "));
    }

    [TestMethod]
    public void ActualizarDescripcion_DescripcionDe101Caracteres_LanzaDescripcionTipoUsuarioInvalidaExcepcion()
    {
        var descripcionLarga = new string('a', 101);

        Assert.ThrowsExactly<DescripcionTipoUsuarioInvalidaExcepcion>(() => docente.ActualizarDescripcion(descripcionLarga));
    }

    [TestMethod]
    public void ActualizarDescripcion_DescripcionDe100Caracteres_GuardaLaDescripcion()
    {
        var descripcionEnElLimite = new string('a', 100);

        docente.ActualizarDescripcion(descripcionEnElLimite);

        Assert.AreEqual(descripcionEnElLimite, docente.Descripcion);
    }

    [TestMethod]
    public void ActualizarTopes_DocenteConTopesValidos_GuardaElMaximoDeUnidades()
    {
        docente.ActualizarTopes(MaxUnidadesValido, MaxPrestamosValido);

        Assert.AreEqual(MaxUnidadesValido, docente.MaxUnidadesPorCatalogo);
    }

    [TestMethod]
    public void ActualizarTopes_DocenteConTopesValidos_GuardaElMaximoDePrestamos()
    {
        docente.ActualizarTopes(MaxUnidadesValido, MaxPrestamosValido);

        Assert.AreEqual(MaxPrestamosValido, docente.MaxPrestamosConcurrentes);
    }

    [TestMethod]
    public void ActualizarTopes_MaxUnidadesEnCero_LanzaTopeInvalidoExcepcion()
    {
        Assert.ThrowsExactly<TopeInvalidoExcepcion>(() => docente.ActualizarTopes(0, MaxPrestamosValido));
    }

    [TestMethod]
    public void ActualizarTopes_MaxUnidadesEn101_LanzaTopeInvalidoExcepcion()
    {
        Assert.ThrowsExactly<TopeInvalidoExcepcion>(() => docente.ActualizarTopes(101, MaxPrestamosValido));
    }

    [TestMethod]
    public void ActualizarTopes_MaxPrestamosEnCero_LanzaTopeInvalidoExcepcion()
    {
        Assert.ThrowsExactly<TopeInvalidoExcepcion>(() => docente.ActualizarTopes(MaxUnidadesValido, 0));
    }

    [TestMethod]
    public void ActualizarTopes_MaxPrestamosEn21_LanzaTopeInvalidoExcepcion()
    {
        Assert.ThrowsExactly<TopeInvalidoExcepcion>(() => docente.ActualizarTopes(MaxUnidadesValido, 21));
    }

    [TestMethod]
    public void ActualizarTopes_TopesEnElLimiteMaximo_GuardaElMaximoDePrestamos()
    {
        docente.ActualizarTopes(100, 20);

        Assert.AreEqual(20, docente.MaxPrestamosConcurrentes);
    }
}
