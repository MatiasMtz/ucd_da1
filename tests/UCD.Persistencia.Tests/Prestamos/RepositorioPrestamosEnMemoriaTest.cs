using UCD.Dominio.Equipamiento;
using UCD.Dominio.Prestamos;
using UCD.Dominio.Usuarios;
using UCD.Dominio.Usuarios.Tipos;
using UCD.Persistencia.Prestamos;

namespace UCD.Persistencia.Tests.Prestamos;

[TestClass]
public class RepositorioPrestamosEnMemoriaTest
{
    private const string MotivoRechazo = "El equipamiento está reservado para un evento";

    private readonly DateTime fechaInicio = new(2026, 10, 5);

    private RepositorioPrestamosEnMemoria repositorio = null!;
    private Usuario solicitante = null!;
    private TipoEquipamiento tipoEquipamiento = null!;

    [TestInitialize]
    public void Inicializar()
    {
        repositorio = new RepositorioPrestamosEnMemoria();
        solicitante = CrearDocente("12345672", "juan@ucd.edu.uy");
        tipoEquipamiento = new TipoEquipamiento
        {
            Nombre = "Notebook",
            DuracionMaximaDias = 5,
            Categoria = Categoria.Computacion
        };
    }

    [TestMethod]
    public void ObtenerTodosPorFechaDescendente_RepositorioVacio_DevuelveListaVacia()
    {
        Assert.IsEmpty(repositorio.ObtenerTodosPorFechaDescendente());
    }

    [TestMethod]
    public void ObtenerTodosPorFechaDescendente_PrestamoAgregado_LoIncluye()
    {
        Prestamo prestamo = CrearPrestamoValido();

        repositorio.Agregar(prestamo);

        Assert.Contains(prestamo, repositorio.ObtenerTodosPorFechaDescendente());
    }

    [TestMethod]
    public void ObtenerVigentesDe_UnSolicitadoYUnRechazado_DevuelveSoloElSolicitado()
    {
        Prestamo solicitado = CrearPrestamoValido();
        repositorio.Agregar(solicitado);
        repositorio.Agregar(CrearPrestamoRechazado());

        IReadOnlyList<Prestamo> vigentes = repositorio.ObtenerVigentesDe(solicitante);

        Assert.AreSame(solicitado, vigentes.Single());
    }

    [TestMethod]
    public void ObtenerDeSolicitante_UnoPropioYUnoDeOtroUsuario_DevuelveSoloElPropio()
    {
        Prestamo propio = CrearPrestamoRechazado();
        repositorio.Agregar(propio);
        repositorio.Agregar(CrearPrestamoDe(CrearDocente("23456783", "ana@ucd.edu.uy")));

        IReadOnlyList<Prestamo> prestamos = repositorio.ObtenerDeSolicitante(solicitante);

        Assert.AreSame(propio, prestamos.Single());
    }

    [TestMethod]
    public void ObtenerEnEstado_UnSolicitadoYUnRechazado_DevuelveSoloElDelEstado()
    {
        Prestamo rechazado = CrearPrestamoRechazado();
        repositorio.Agregar(CrearPrestamoValido());
        repositorio.Agregar(rechazado);

        IReadOnlyList<Prestamo> rechazados = repositorio.ObtenerEnEstado(EstadoPrestamo.Rechazado);

        Assert.AreSame(rechazado, rechazados.Single());
    }

    [TestMethod]
    public void ObtenerActivosVencidosDe_PrestamoActivoPasadaLaFechaEsperada_LoDevuelve()
    {
        Prestamo prestamo = CrearPrestamoActivo();
        repositorio.Agregar(prestamo);

        IReadOnlyList<Prestamo> vencidos = repositorio.ObtenerActivosVencidosDe(solicitante,
            prestamo.FechaEsperadaDevolucion.AddDays(1));

        Assert.AreSame(prestamo, vencidos.Single());
    }

    [TestMethod]
    public void ObtenerActivosVencidosDe_PrestamoActivoEnFecha_NoLoDevuelve()
    {
        Prestamo prestamo = CrearPrestamoActivo();
        repositorio.Agregar(prestamo);

        IReadOnlyList<Prestamo> vencidos = repositorio.ObtenerActivosVencidosDe(solicitante,
            prestamo.FechaEsperadaDevolucion);

        Assert.IsEmpty(vencidos);
    }

    [TestMethod]
    public void ObtenerTodosPorFechaDescendente_DosPrestamos_DevuelveElMasRecientePrimero()
    {
        Prestamo masReciente = new Prestamo(solicitante, tipoEquipamiento, 1, fechaInicio.AddDays(1),
            new CalculadoraDiasHabiles([]));
        repositorio.Agregar(CrearPrestamoValido());
        repositorio.Agregar(masReciente);

        IReadOnlyList<Prestamo> prestamos = repositorio.ObtenerTodosPorFechaDescendente();

        Assert.AreSame(masReciente, prestamos.First());
    }

    private Usuario CrearDocente(string dni, string email)
    {
        var usuario = new Usuario(dni, "Juan", "Pérez", email, "Clave1234");
        usuario.CambiarTipo(new Docente());
        return usuario;
    }

    private Prestamo CrearPrestamoValido()
    {
        return CrearPrestamoDe(solicitante);
    }

    private Prestamo CrearPrestamoDe(Usuario usuario)
    {
        return new Prestamo(usuario, tipoEquipamiento, 1, fechaInicio, new CalculadoraDiasHabiles([]));
    }

    private Prestamo CrearPrestamoRechazado()
    {
        Prestamo prestamo = CrearPrestamoValido();
        prestamo.Rechazar(null, MotivoRechazo);
        return prestamo;
    }

    private Prestamo CrearPrestamoActivo()
    {
        var unidad = new UnidadFisica("EQP-0001", "Depósito central", null);
        tipoEquipamiento.AgregarUnidadFisica(unidad);
        Prestamo prestamo = CrearPrestamoValido();
        prestamo.AsignarUnidades([unidad]);
        return prestamo;
    }
}
