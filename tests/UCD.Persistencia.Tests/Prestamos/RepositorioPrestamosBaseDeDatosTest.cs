using UCD.Dominio.Equipamiento;
using UCD.Dominio.Prestamos;
using UCD.Dominio.Usuarios;
using UCD.Dominio.Usuarios.Tipos;
using UCD.Persistencia.Prestamos;

namespace UCD.Persistencia.Tests.Prestamos;

[TestClass]
public class RepositorioPrestamosBaseDeDatosTest
{
    private const int CantidadValida = 1;
    private const int DuracionMaximaDias = 5;
    private const string DescripcionDocente = "Docente de la universidad";

    private readonly DateTime fechaInicio = new(2026, 10, 5, 10, 0, 0);

    private ContextoUCD contexto = null!;
    private RepositorioPrestamosBaseDeDatos repositorio = null!;
    private Usuario solicitante = null!;
    private TipoEquipamiento tipoEquipamiento = null!;

    [TestInitialize]
    public void Inicializar()
    {
        contexto = ContextoEnMemoria.Crear();
        repositorio = new RepositorioPrestamosBaseDeDatos(contexto);

        solicitante = new Usuario("12345672", "Juan", "Pérez", "juan@ucd.edu.uy", "Clave1234");
        var docente = new Docente();
        docente.ActualizarDescripcion(DescripcionDocente);
        solicitante.CambiarTipo(docente);

        var catalogo = new Catalogo { Nombre = "Electrónica" };
        tipoEquipamiento = new TipoEquipamiento
        {
            Nombre = "Notebook",
            DuracionMaximaDias = DuracionMaximaDias,
            Categoria = Categoria.Computacion
        };
        catalogo.AgregarTipoEquipamiento(tipoEquipamiento);
    }

    [TestCleanup]
    public void Limpiar()
    {
        contexto.Dispose();
    }

    private Prestamo CrearPrestamo()
    {
        return new Prestamo(solicitante, tipoEquipamiento, CantidadValida, fechaInicio, new CalculadoraDiasHabiles([]));
    }

    [TestMethod]
    public void Agregar_PrestamoValido_SeGuardaEnLaBase()
    {
        repositorio.Agregar(CrearPrestamo());
        contexto.ChangeTracker.Clear();

        Assert.AreEqual(CantidadValida, contexto.Prestamos.Single().Cantidad);
    }
}
