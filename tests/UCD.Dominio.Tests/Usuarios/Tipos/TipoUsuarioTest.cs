using UCD.Dominio.Excepciones;
using UCD.Dominio.Usuarios.Tipos;

namespace UCD.Dominio.Tests.Usuarios.Tipos;

[TestClass]
public class TipoUsuarioTest
{
    private const string DescripcionValida = "Personal docente que solicita equipamiento para sus clases";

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
}
