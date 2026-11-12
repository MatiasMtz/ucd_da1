using UCD.Dominio.Devoluciones;
using UCD.Dominio.Equipamiento;

namespace UCD.Dominio.Tests.Devoluciones;

[TestClass]
public class CondicionDevolucionTest
{
    private UnidadFisica unidadPrestada = null!;

    [TestInitialize]
    public void Inicializar()
    {
        unidadPrestada = new UnidadFisica("EQP-0042", "Depósito Central", "SN-123456");
        unidadPrestada.Prestar();
    }

    [TestMethod]
    public void AplicarA_CondicionSinObservaciones_UnidadQuedaDisponible()
    {
        var condicion = new CondicionSinObservaciones();

        condicion.AplicarA(unidadPrestada);

        Assert.AreEqual(EstadoUnidadFisica.Disponible, unidadPrestada.Estado);
    }

    [TestMethod]
    public void AplicarA_CondicionConFallas_UnidadQuedaEnMantenimiento()
    {
        var condicion = new CondicionConFallas();

        condicion.AplicarA(unidadPrestada);

        Assert.AreEqual(EstadoUnidadFisica.EnMantenimiento, unidadPrestada.Estado);
    }

    [TestMethod]
    public void AplicarA_CondicionDañada_UnidadQuedaEnMantenimiento()
    {
        var condicion = new CondicionDañada();

        condicion.AplicarA(unidadPrestada);

        Assert.AreEqual(EstadoUnidadFisica.EnMantenimiento, unidadPrestada.Estado);
    }

    [TestMethod]
    [DataRow(typeof(CondicionSinObservaciones), "Sin observaciones")]
    [DataRow(typeof(CondicionConFallas), "Con fallas")]
    [DataRow(typeof(CondicionDañada), "Dañada")]
    public void Nombre_CadaCondicion_DevuelveSuNombreParaMostrar(Type tipoCondicion, string nombreEsperado)
    {
        var condicion = (CondicionDevolucion)Activator.CreateInstance(tipoCondicion)!;

        var nombre = condicion.Nombre;

        Assert.AreEqual(nombreEsperado, nombre);
    }
}
