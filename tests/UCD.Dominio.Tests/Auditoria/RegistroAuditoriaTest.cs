using UCD.Dominio.Auditoria;
using UCD.Dominio.Excepciones;
using UCD.Dominio.Usuarios;

namespace UCD.Dominio.Tests.Auditoria;

[TestClass]
public class RegistroAuditoriaTest
{
    private const string AccionValida = "Solicitud de préstamo";

    private readonly DateTime fechaHoraValida = new(2026, 11, 8, 10, 30, 0);

    private Usuario ejecutor = null!;

    [TestInitialize]
    public void Inicializar()
    {
        ejecutor = new Usuario("12345672", "Ana", "Pérez", "ana@ucd.edu.uy", "Clave1234");
    }

    [TestMethod]
    public void Constructor_DatosValidos_AsignaLaAccion()
    {
        var registro = new RegistroAuditoria(fechaHoraValida, ejecutor, AccionValida);

        Assert.AreEqual(AccionValida, registro.Accion);
    }

    [TestMethod]
    public void Constructor_DatosValidos_AsignaLaFechaHora()
    {
        var registro = new RegistroAuditoria(fechaHoraValida, ejecutor, AccionValida);

        Assert.AreEqual(fechaHoraValida, registro.FechaHora);
    }

    [TestMethod]
    public void Constructor_ConEjecutor_AsignaElEjecutor()
    {
        var registro = new RegistroAuditoria(fechaHoraValida, ejecutor, AccionValida);

        Assert.AreSame(ejecutor, registro.Ejecutor);
    }

    [TestMethod]
    public void Constructor_SinEjecutor_EsDelSistema()
    {
        var registro = new RegistroAuditoria(fechaHoraValida, null, AccionValida);

        Assert.IsTrue(registro.EsDelSistema);
    }

    [TestMethod]
    public void Constructor_FechaVacia_LanzaRegistroAuditoriaInvalidoExcepcion()
    {
        Assert.ThrowsExactly<RegistroAuditoriaInvalidoExcepcion>(
            () => new RegistroAuditoria(default, ejecutor, AccionValida));
    }

    [TestMethod]
    public void Constructor_AccionVacia_LanzaRegistroAuditoriaInvalidoExcepcion()
    {
        Assert.ThrowsExactly<RegistroAuditoriaInvalidoExcepcion>(
            () => new RegistroAuditoria(fechaHoraValida, ejecutor, "   "));
    }

    [TestMethod]
    public void FechaHoraIso8601_RegistroValido_DevuelveLaFechaEnFormatoIso8601()
    {
        var registro = new RegistroAuditoria(fechaHoraValida, ejecutor, AccionValida);

        Assert.AreEqual("2026-11-08T10:30:00", registro.FechaHoraIso8601);
    }

    [TestMethod]
    public void NombreEjecutor_SinEjecutor_DevuelveSistema()
    {
        var registro = new RegistroAuditoria(fechaHoraValida, null, AccionValida);

        Assert.AreEqual("Sistema", registro.NombreEjecutor);
    }

    [TestMethod]
    public void NombreEjecutor_ConEjecutor_DevuelveSuNombreYApellido()
    {
        var registro = new RegistroAuditoria(fechaHoraValida, ejecutor, AccionValida);

        Assert.AreEqual("Ana Pérez", registro.NombreEjecutor);
    }

    [TestMethod]
    public void EsDelSistema_ConEjecutor_DevuelveFalse()
    {
        var registro = new RegistroAuditoria(fechaHoraValida, ejecutor, AccionValida);

        Assert.IsFalse(registro.EsDelSistema);
    }
}
