using UCD.Servicios.Exportacion;

namespace UCD.Servicios.Tests.Exportacion;

[TestClass]
public class TablaDePrestamosTest
{
    private TablaDePrestamos tablaDePrestamos = null!;

    [TestInitialize]
    public void Inicializar()
    {
        tablaDePrestamos = new TablaDePrestamos();
    }

    [TestMethod]
    public void Crear_SinSolicitudes_EsLaTablaDePrestamosConSusEncabezados()
    {
        var tabla = tablaDePrestamos.Crear([]);

        var encabezadosEsperados = new List<string>
        {
            "N.º de préstamo", "Catálogo", "Fecha de solicitud", "Solicitante", "Correo", "Tipo de equipamiento",
            "Cantidad", "Fecha de inicio", "Devolución esperada", "Estado", "Resuelto por", "Motivo de rechazo",
            "Unidades asignadas"
        };
        Assert.AreEqual("Préstamos", tabla.Nombre);
        CollectionAssert.AreEqual(encabezadosEsperados, tabla.Encabezados.ToList());
    }
}
