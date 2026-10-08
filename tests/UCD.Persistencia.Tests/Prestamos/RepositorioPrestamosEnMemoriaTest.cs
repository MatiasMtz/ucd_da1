using UCD.Dominio.Equipamiento;
using UCD.Dominio.Prestamos;
using UCD.Dominio.Usuarios;
using UCD.Dominio.Usuarios.Tipos;
using UCD.Persistencia.Prestamos;

namespace UCD.Persistencia.Tests.Prestamos;

[TestClass]
public class RepositorioPrestamosEnMemoriaTest
{
    private RepositorioPrestamosEnMemoria repositorio = null!;

    [TestInitialize]
    public void Inicializar()
    {
        repositorio = new RepositorioPrestamosEnMemoria();
    }

    [TestMethod]
    public void ObtenerTodos_RepositorioVacio_DevuelveListaVacia()
    {
        Assert.IsEmpty(repositorio.ObtenerTodos());
    }

    [TestMethod]
    public void ObtenerTodos_PrestamoAgregado_LoIncluye()
    {
        Prestamo prestamo = CrearPrestamoValido();

        repositorio.Agregar(prestamo);

        Assert.Contains(prestamo, repositorio.ObtenerTodos());
    }

    private Prestamo CrearPrestamoValido()
    {
        var solicitante = new Usuario("12345672", "Juan", "Pérez", "juan@ucd.edu.uy", "Clave1234");
        solicitante.CambiarTipo(new Docente());
        var tipoEquipamiento = new TipoEquipamiento
        {
            Nombre = "Notebook",
            DuracionMaximaDias = 5,
            Categoria = Categoria.Computacion
        };

        return new Prestamo(solicitante, tipoEquipamiento, 1, new DateTime(2026, 10, 5), new CalculadoraDiasHabiles([]));
    }
}
