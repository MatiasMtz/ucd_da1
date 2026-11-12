using UCD.Dominio.Equipamiento;
using UCD.Dominio.Historial;
using UCD.Dominio.Prestamos;
using UCD.Dominio.Usuarios;
using UCD.Dominio.Usuarios.Tipos;
using UCD.Servicios.Exportacion;

namespace UCD.Servicios.Tests.Exportacion;

[TestClass]
public class TablaDePrestamosTest
{
    private readonly DateTime fechaSolicitud = new(2026, 10, 5, 10, 30, 0);
    private readonly DateTime fechaInicio = new(2026, 10, 6);

    private TablaDePrestamos tablaDePrestamos = null!;
    private Prestamo prestamo = null!;
    private UnidadFisica unidad = null!;

    private const int ColumnaResueltoPor = 10;
    private const int ColumnaMotivoRechazo = 11;

    [TestInitialize]
    public void Inicializar()
    {
        tablaDePrestamos = new TablaDePrestamos();

        var solicitante = new Usuario("12345672", "Juan", "Pérez", "juan@ucd.edu.uy", "Clave1234");
        solicitante.CambiarTipo(new Docente());
        var catalogo = new Catalogo { Nombre = "Electrónica" };
        var tipo = new TipoEquipamiento { Nombre = "Notebook", DuracionMaximaDias = 5, Categoria = Categoria.Computacion };
        catalogo.AgregarTipoEquipamiento(tipo);
        unidad = new UnidadFisica("EQP-0001", "Depósito central", null);
        tipo.AgregarUnidadFisica(unidad);
        prestamo = new Prestamo(solicitante, tipo, 1, fechaInicio, new CalculadoraDiasHabiles([]));
    }

    private static Usuario CrearResolutor()
    {
        var resolutor = new Usuario("23456783", "Ana", "Gómez", "ana@ucd.edu.uy", "Clave1234");
        resolutor.CambiarTipo(new Supervisor());
        return resolutor;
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

    [TestMethod]
    public void Crear_PrestamoActivo_ArmaUnaFilaConSusDatos()
    {
        prestamo.AsignarUnidades([unidad]);

        var tabla = tablaDePrestamos.Crear([new MovimientoSolicitud(fechaSolicitud, prestamo)]);

        var filaEsperada = new List<string>
        {
            "0", "Electrónica", "2026-10-05 10:30", "Juan Pérez", "juan@ucd.edu.uy", "Notebook", "1",
            "2026-10-06", "2026-10-13", "Activo", "", "", "EQP-0001"
        };
        CollectionAssert.AreEqual(filaEsperada, tabla.Filas.Single().ToList());
    }

    [TestMethod]
    public void Crear_PrestamoRechazado_IncluyeQuienLoResolvioYElMotivo()
    {
        prestamo.Rechazar(CrearResolutor(), "No hay unidades disponibles");

        var tabla = tablaDePrestamos.Crear([new MovimientoSolicitud(fechaSolicitud, prestamo)]);

        var fila = tabla.Filas.Single();
        Assert.AreEqual("Ana Gómez", fila[ColumnaResueltoPor]);
        Assert.AreEqual("No hay unidades disponibles", fila[ColumnaMotivoRechazo]);
    }
}
