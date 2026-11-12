using UCD.Dominio.Devoluciones;
using UCD.Dominio.Equipamiento;
using UCD.Dominio.Prestamos;
using UCD.Dominio.Usuarios;
using UCD.Dominio.Usuarios.Tipos;
using UCD.Servicios.Exportacion;

namespace UCD.Servicios.Tests.Exportacion;

[TestClass]
public class TablaDeDevolucionesTest
{
    private readonly DateTime fechaDevolucion = new(2026, 10, 8, 16, 0, 0);

    private TablaDeDevoluciones tablaDeDevoluciones = null!;
    private Prestamo prestamo = null!;
    private UnidadFisica unidad = null!;
    private Usuario funcionario = null!;

    private const int ColumnaUnidadesDevueltas = 6;

    [TestInitialize]
    public void Inicializar()
    {
        tablaDeDevoluciones = new TablaDeDevoluciones();

        var solicitante = new Usuario("12345672", "Juan", "Pérez", "juan@ucd.edu.uy", "Clave1234");
        solicitante.CambiarTipo(new Docente());
        funcionario = new Usuario("23456783", "Ana", "Gómez", "ana@ucd.edu.uy", "Clave1234");
        funcionario.CambiarTipo(new FuncionarioCentroEquipamiento());
        var catalogo = new Catalogo { Nombre = "Electrónica" };
        var tipo = new TipoEquipamiento { Nombre = "Notebook", DuracionMaximaDias = 5, Categoria = Categoria.Computacion };
        catalogo.AgregarTipoEquipamiento(tipo);
        unidad = new UnidadFisica("EQP-0001", "Depósito central", null);
        tipo.AgregarUnidadFisica(unidad);
        prestamo = new Prestamo(solicitante, tipo, 1, new DateTime(2026, 10, 6), new CalculadoraDiasHabiles([]));
        prestamo.AsignarUnidades([unidad]);
    }

    private Devolucion CrearDevolucion(CondicionDevolucion condicion, string? observaciones)
    {
        return new Devolucion(prestamo, funcionario, fechaDevolucion,
            [new DetalleDevolucion(unidad, condicion, observaciones)]);
    }

    [TestMethod]
    public void Crear_SinDevoluciones_EsLaTablaDeDevolucionesConSusEncabezados()
    {
        var tabla = tablaDeDevoluciones.Crear([]);

        var encabezadosEsperados = new List<string>
        {
            "N.º de préstamo", "Catálogo", "Fecha de devolución", "Solicitante", "Tipo de equipamiento",
            "Registrada por", "Unidades devueltas"
        };
        Assert.AreEqual("Devoluciones", tabla.Nombre);
        CollectionAssert.AreEqual(encabezadosEsperados, tabla.Encabezados.ToList());
    }

    [TestMethod]
    public void Crear_DevolucionSinObservaciones_ArmaUnaFilaConSusDatos()
    {
        var devolucion = CrearDevolucion(new CondicionSinObservaciones(), null);

        var tabla = tablaDeDevoluciones.Crear([devolucion]);

        var filaEsperada = new List<string>
        {
            "0", "Electrónica", "2026-10-08 16:00", "Juan Pérez", "Notebook", "Ana Gómez", "EQP-0001: Sin observaciones"
        };
        CollectionAssert.AreEqual(filaEsperada, tabla.Filas.Single().ToList());
    }

    [TestMethod]
    public void Crear_DetalleConObservaciones_AgregaLasObservacionesALaUnidad()
    {
        var devolucion = CrearDevolucion(new CondicionConFallas(), "La pantalla tiene un píxel muerto");

        var tabla = tablaDeDevoluciones.Crear([devolucion]);

        Assert.AreEqual("EQP-0001: Con fallas (La pantalla tiene un píxel muerto)", tabla.Filas.Single()[ColumnaUnidadesDevueltas]);
    }
}
