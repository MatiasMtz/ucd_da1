using UCD.Dominio.Devoluciones;
using UCD.Dominio.Equipamiento;
using UCD.Dominio.Prestamos;
using UCD.Dominio.Usuarios;
using UCD.Dominio.Usuarios.Tipos;
using UCD.Persistencia.Devoluciones;

namespace UCD.Persistencia.Tests.Devoluciones;

[TestClass]
public class RepositorioDevolucionesEnMemoriaTest
{
    private const string UbicacionValida = "Depósito Central";

    private RepositorioDevolucionesEnMemoria repositorio = null!;

    [TestInitialize]
    public void Inicializar()
    {
        repositorio = new RepositorioDevolucionesEnMemoria();
    }

    private Devolucion CrearDevolucionValida()
    {
        var solicitante = new Usuario("12345672", "Juan", "Pérez", "juan@ucd.edu.uy", "Clave1234");
        solicitante.CambiarTipo(new Docente());
        var funcionario = new Usuario("30000004", "Ana", "Gómez", "ana@ucd.edu.uy", "Clave1234");
        funcionario.CambiarTipo(new FuncionarioCentroEquipamiento());

        var tipo = new TipoEquipamiento { Nombre = "Notebook", DuracionMaximaDias = 5, Categoria = Categoria.Computacion };
        var unidad = new UnidadFisica("NTB-0001", UbicacionValida, null);
        tipo.AgregarUnidadFisica(unidad);

        var fechaInicio = new DateTime(2026, 10, 5, 10, 0, 0);
        var prestamo = new Prestamo(solicitante, tipo, 1, fechaInicio, new CalculadoraDiasHabiles([]));
        prestamo.AsignarUnidades([unidad]);

        return new Devolucion(prestamo, funcionario, fechaInicio.AddDays(2),
            [new DetalleDevolucion(unidad, new CondicionSinObservaciones(), null)]);
    }

    [TestMethod]
    public void ObtenerTodas_RepositorioVacio_DevuelveListaVacia()
    {
        Assert.IsEmpty(repositorio.ObtenerTodas());
    }

    [TestMethod]
    public void Agregar_DevolucionValida_SeObtieneEnTodas()
    {
        var devolucion = CrearDevolucionValida();

        repositorio.Agregar(devolucion);

        Assert.Contains(devolucion, repositorio.ObtenerTodas());
    }
}
