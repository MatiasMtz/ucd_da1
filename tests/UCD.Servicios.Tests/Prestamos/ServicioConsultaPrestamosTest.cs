using UCD.Dominio.Equipamiento;
using UCD.Dominio.Prestamos;
using UCD.Dominio.Usuarios;
using UCD.Dominio.Usuarios.Tipos;
using UCD.Servicios.Excepciones;
using UCD.Servicios.Prestamos;
using UCD.Servicios.Tests.Fakes;

namespace UCD.Servicios.Tests.Prestamos;

[TestClass]
public class ServicioConsultaPrestamosTest
{
    private readonly DateTime fechaInicio = new(2026, 10, 5, 10, 0, 0);

    private RepositorioPrestamosFake repositorio = null!;
    private ServicioConsultaPrestamos servicio = null!;
    private Usuario supervisor = null!;
    private TipoEquipamiento tipoEquipamiento = null!;

    [TestInitialize]
    public void Inicializar()
    {
        repositorio = new RepositorioPrestamosFake();
        servicio = new ServicioConsultaPrestamos(repositorio);
        supervisor = CrearUsuarioDeTipo("23456783", "ana@ucd.edu.uy", new Supervisor());
        tipoEquipamiento = new TipoEquipamiento
        {
            Nombre = "Notebook",
            DuracionMaximaDias = 5,
            Categoria = Categoria.Computacion
        };
        tipoEquipamiento.AgregarUnidadFisica(new UnidadFisica("NTB-0001", "Depósito central", null));
    }

    private Usuario CrearUsuarioDeTipo(string dni, string email, TipoUsuario tipo)
    {
        var usuario = new Usuario(dni, "Ana", "Gómez", email, "Clave1234");
        usuario.CambiarTipo(tipo);
        return usuario;
    }

    private Prestamo CrearPrestamo(string dni, string email, DateTime inicio)
    {
        Usuario solicitante = CrearUsuarioDeTipo(dni, email, new Docente());
        var prestamo = new Prestamo(solicitante, tipoEquipamiento, 1, inicio, new CalculadoraDiasHabiles([]));
        repositorio.Agregar(prestamo);
        return prestamo;
    }

    [TestMethod]
    public void Constructor_RepositorioNulo_LanzaRepositorioNuloExcepcion()
    {
        IRepositorioPrestamos repositorioNulo = null!;

        Assert.ThrowsExactly<RepositorioNuloExcepcion>(() => new ServicioConsultaPrestamos(repositorioNulo));
    }

    [TestMethod]
    public void ConsultarEstados_Supervisor_DevuelveLosPrestamosDeTodosLosSolicitantesYEstados()
    {
        Prestamo solicitado = CrearPrestamo("12345672", "juan@ucd.edu.uy", fechaInicio);
        Prestamo activo = CrearPrestamo("45678905", "luis@ucd.edu.uy", fechaInicio);
        activo.AsignarUnidades([.. tipoEquipamiento.UnidadesFisicas]);

        IReadOnlyList<Prestamo> prestamos = servicio.ConsultarEstados(supervisor);

        CollectionAssert.AreEquivalent(new[] { solicitado, activo }, prestamos.ToList());
    }

    [TestMethod]
    public void ConsultarEstados_Docente_LanzaUsuarioNoAutorizadoExcepcion()
    {
        Usuario docente = CrearUsuarioDeTipo("45678905", "luis@ucd.edu.uy", new Docente());

        Assert.ThrowsExactly<UsuarioNoAutorizadoExcepcion>(() => servicio.ConsultarEstados(docente));
    }

    [TestMethod]
    public void ConsultarEstados_UsuarioNulo_LanzaUsuarioNuloExcepcion()
    {
        Usuario usuarioNulo = null!;

        Assert.ThrowsExactly<UsuarioNuloExcepcion>(() => servicio.ConsultarEstados(usuarioNulo));
    }

    [TestMethod]
    public void ConsultarEstados_VariosPrestamos_DevuelveDelMasRecienteAlMasAntiguo()
    {
        CrearPrestamo("12345672", "juan@ucd.edu.uy", fechaInicio);
        Prestamo posterior = CrearPrestamo("45678905", "luis@ucd.edu.uy", fechaInicio.AddDays(1));

        IReadOnlyList<Prestamo> prestamos = servicio.ConsultarEstados(supervisor);

        Assert.AreSame(posterior, prestamos[0]);
    }
}
