using UCD.Dominio.Historial;
using UCD.Dominio.Usuarios;

namespace UCD.Dominio.Tests.Historial;

[TestClass]
public class MovimientoDeSolicitudTest
{
    private readonly DateTime fechaHoraValida = new(2026, 10, 1, 10, 30, 0);

    private Usuario solicitante = null!;

    [TestInitialize]
    public void Inicializar()
    {
        solicitante = new Usuario("12345672", "Juan", "Pérez", "juan@ucd.edu.uy", "Clave1234");
    }

    [TestMethod]
    public void Constructor_Solicitud_AsignaTipoSolicitud()
    {
        var movimiento = new MovimientoDeSolicitud(fechaHoraValida, TipoMovimiento.Solicitud, solicitante, null);

        Assert.AreEqual(TipoMovimiento.Solicitud, movimiento.Tipo);
    }

    [TestMethod]
    public void Constructor_Solicitud_AsignaSolicitante()
    {
        var movimiento = new MovimientoDeSolicitud(fechaHoraValida, TipoMovimiento.Solicitud, solicitante, null);

        Assert.AreSame(solicitante, movimiento.Solicitante);
    }
}
