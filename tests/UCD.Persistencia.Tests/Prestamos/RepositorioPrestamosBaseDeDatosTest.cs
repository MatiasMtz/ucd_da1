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
    private const string DescripcionSupervisor = "Supervisor del centro de equipamiento";
    private const string IdentificacionUnidad = "EQP-0001";
    private const string NombreCatalogo = "Electrónica";
    private const string MotivoRechazo = "El equipamiento está reservado para un evento";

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

        var catalogo = new Catalogo { Nombre = NombreCatalogo };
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
        return CrearPrestamoDe(solicitante);
    }

    private Prestamo CrearPrestamoDe(Usuario usuario)
    {
        return new Prestamo(usuario, tipoEquipamiento, CantidadValida, fechaInicio, new CalculadoraDiasHabiles([]));
    }

    private Prestamo CrearPrestamoActivo()
    {
        var unidad = new UnidadFisica(IdentificacionUnidad, "Depósito central", null);
        tipoEquipamiento.AgregarUnidadFisica(unidad);
        Prestamo prestamo = CrearPrestamo();
        prestamo.AsignarUnidades([unidad]);
        return prestamo;
    }

    private Prestamo CrearPrestamoRechazado()
    {
        Prestamo prestamo = CrearPrestamo();
        prestamo.Rechazar(null, MotivoRechazo);
        return prestamo;
    }

    private Usuario CrearOtroUsuario()
    {
        var docente = new Docente();
        docente.ActualizarDescripcion(DescripcionDocente);
        return CrearOtroUsuarioDeTipo(docente);
    }

    private Usuario CrearSupervisor()
    {
        var supervisor = new Supervisor();
        supervisor.ActualizarDescripcion(DescripcionSupervisor);
        return CrearOtroUsuarioDeTipo(supervisor);
    }

    private Usuario CrearOtroUsuarioDeTipo(TipoUsuario tipo)
    {
        var otroUsuario = new Usuario("23456783", "Ana", "Gómez", "ana@ucd.edu.uy", "Clave1234");
        otroUsuario.CambiarTipo(tipo);
        return otroUsuario;
    }

    [TestMethod]
    public void Agregar_PrestamoValido_SeGuardaEnLaBase()
    {
        repositorio.Agregar(CrearPrestamo());
        contexto.ChangeTracker.Clear();

        Assert.AreEqual(CantidadValida, contexto.Prestamos.Single().Cantidad);
    }

    [TestMethod]
    public void ObtenerVigentesDe_PrestamoSolicitado_LoDevuelve()
    {
        repositorio.Agregar(CrearPrestamo());
        contexto.ChangeTracker.Clear();

        IReadOnlyList<Prestamo> vigentes = repositorio.ObtenerVigentesDe(solicitante);

        Assert.HasCount(1, vigentes);
    }

    [TestMethod]
    public void ObtenerVigentesDe_PrestamoRechazado_NoLoDevuelve()
    {
        repositorio.Agregar(CrearPrestamoRechazado());
        contexto.ChangeTracker.Clear();

        IReadOnlyList<Prestamo> vigentes = repositorio.ObtenerVigentesDe(solicitante);

        Assert.IsEmpty(vigentes);
    }

    [TestMethod]
    public void ObtenerVigentesDe_PrestamoDevuelto_NoLoDevuelve()
    {
        Prestamo prestamo = CrearPrestamoActivo();
        prestamo.Devolver();
        repositorio.Agregar(prestamo);
        contexto.ChangeTracker.Clear();

        IReadOnlyList<Prestamo> vigentes = repositorio.ObtenerVigentesDe(solicitante);

        Assert.IsEmpty(vigentes);
    }

    [TestMethod]
    public void ObtenerVigentesDe_PrestamoDeOtroUsuario_NoLoDevuelve()
    {
        repositorio.Agregar(CrearPrestamoDe(CrearOtroUsuario()));
        contexto.ChangeTracker.Clear();

        IReadOnlyList<Prestamo> vigentes = repositorio.ObtenerVigentesDe(solicitante);

        Assert.IsEmpty(vigentes);
    }

    [TestMethod]
    public void ObtenerVigentesDe_PrestamoActivo_SeRecuperaConSusUnidades()
    {
        repositorio.Agregar(CrearPrestamoActivo());
        contexto.ChangeTracker.Clear();

        Prestamo prestamo = repositorio.ObtenerVigentesDe(solicitante).Single();

        Assert.AreEqual(IdentificacionUnidad, prestamo.UnidadesAsignadas.Single().Identificacion);
    }

    [TestMethod]
    public void ObtenerVigentesDe_PrestamoSolicitado_SeRecuperaConSuCatalogo()
    {
        repositorio.Agregar(CrearPrestamo());
        contexto.ChangeTracker.Clear();

        Prestamo prestamo = repositorio.ObtenerVigentesDe(solicitante).Single();

        Assert.AreEqual(NombreCatalogo, prestamo.Catalogo?.Nombre);
    }

    [TestMethod]
    public void ObtenerEnEstado_PrestamoEnEseEstado_LoDevuelve()
    {
        repositorio.Agregar(CrearPrestamo());
        contexto.ChangeTracker.Clear();

        IReadOnlyList<Prestamo> solicitados = repositorio.ObtenerEnEstado(EstadoPrestamo.Solicitado);

        Assert.HasCount(1, solicitados);
    }

    [TestMethod]
    public void ObtenerEnEstado_PrestamoEnOtroEstado_NoLoDevuelve()
    {
        repositorio.Agregar(CrearPrestamoRechazado());
        contexto.ChangeTracker.Clear();

        IReadOnlyList<Prestamo> solicitados = repositorio.ObtenerEnEstado(EstadoPrestamo.Solicitado);

        Assert.IsEmpty(solicitados);
    }

    [TestMethod]
    public void ObtenerEnEstado_PrestamoSolicitado_SeRecuperaConElTipoDelSolicitante()
    {
        repositorio.Agregar(CrearPrestamo());
        contexto.ChangeTracker.Clear();

        Prestamo prestamo = repositorio.ObtenerEnEstado(EstadoPrestamo.Solicitado).Single();

        Assert.IsInstanceOfType<Docente>(prestamo.Solicitante.Tipo);
    }

    [TestMethod]
    public void ObtenerEnEstado_PrestamoSolicitado_SeRecuperaConLasUnidadesDelTipo()
    {
        tipoEquipamiento.AgregarUnidadFisica(new UnidadFisica(IdentificacionUnidad, "Depósito central", null));
        repositorio.Agregar(CrearPrestamo());
        contexto.ChangeTracker.Clear();

        Prestamo prestamo = repositorio.ObtenerEnEstado(EstadoPrestamo.Solicitado).Single();

        Assert.HasCount(1, prestamo.TipoEquipamiento.UnidadesFisicas);
    }

    [TestMethod]
    public void ObtenerDeSolicitante_PrestamoRechazado_LoDevuelve()
    {
        repositorio.Agregar(CrearPrestamoRechazado());
        contexto.ChangeTracker.Clear();

        IReadOnlyList<Prestamo> prestamos = repositorio.ObtenerDeSolicitante(solicitante);

        Assert.HasCount(1, prestamos);
    }

    [TestMethod]
    public void ObtenerDeSolicitante_PrestamoDeOtroUsuario_NoLoDevuelve()
    {
        repositorio.Agregar(CrearPrestamoDe(CrearOtroUsuario()));
        contexto.ChangeTracker.Clear();

        IReadOnlyList<Prestamo> prestamos = repositorio.ObtenerDeSolicitante(solicitante);

        Assert.IsEmpty(prestamos);
    }

    [TestMethod]
    public void ObtenerDeSolicitante_PrestamoRechazadoPorUnResolutor_SeRecuperaConSuResolutor()
    {
        Usuario resolutor = CrearSupervisor();
        Prestamo prestamo = CrearPrestamo();
        prestamo.Rechazar(resolutor, MotivoRechazo);
        repositorio.Agregar(prestamo);
        contexto.ChangeTracker.Clear();

        Prestamo recuperado = repositorio.ObtenerDeSolicitante(solicitante).Single();

        Assert.AreEqual(resolutor.Dni, recuperado.Resolutor?.Dni);
    }

    [TestMethod]
    public void ObtenerActivosVencidosDe_PrestamoActivoPasadaLaFechaEsperada_LoDevuelve()
    {
        Prestamo prestamo = CrearPrestamoActivo();
        repositorio.Agregar(prestamo);
        DateTime diaSiguiente = prestamo.FechaEsperadaDevolucion.AddDays(1);
        contexto.ChangeTracker.Clear();

        IReadOnlyList<Prestamo> vencidos = repositorio.ObtenerActivosVencidosDe(solicitante, diaSiguiente);

        Assert.HasCount(1, vencidos);
    }

    [TestMethod]
    public void ObtenerActivosVencidosDe_PrestamoActivoElDiaDeLaFechaEsperada_NoLoDevuelve()
    {
        Prestamo prestamo = CrearPrestamoActivo();
        repositorio.Agregar(prestamo);
        DateTime finDelDiaEsperado = prestamo.FechaEsperadaDevolucion.Date.AddHours(23);
        contexto.ChangeTracker.Clear();

        IReadOnlyList<Prestamo> vencidos = repositorio.ObtenerActivosVencidosDe(solicitante, finDelDiaEsperado);

        Assert.IsEmpty(vencidos);
    }

    [TestMethod]
    public void ObtenerActivosVencidosDe_PrestamoDevueltoPasadaLaFechaEsperada_NoLoDevuelve()
    {
        Prestamo prestamo = CrearPrestamoActivo();
        prestamo.Devolver();
        repositorio.Agregar(prestamo);
        DateTime diaSiguiente = prestamo.FechaEsperadaDevolucion.AddDays(1);
        contexto.ChangeTracker.Clear();

        IReadOnlyList<Prestamo> vencidos = repositorio.ObtenerActivosVencidosDe(solicitante, diaSiguiente);

        Assert.IsEmpty(vencidos);
    }

    [TestMethod]
    public void ObtenerActivosVencidosDe_PrestamoVencidoDeOtroUsuario_NoLoDevuelve()
    {
        Prestamo prestamo = CrearPrestamoDe(CrearOtroUsuario());
        tipoEquipamiento.AgregarUnidadFisica(new UnidadFisica(IdentificacionUnidad, "Depósito central", null));
        prestamo.AsignarUnidades(tipoEquipamiento.UnidadesFisicas.ToList());
        repositorio.Agregar(prestamo);
        DateTime diaSiguiente = prestamo.FechaEsperadaDevolucion.AddDays(1);
        contexto.ChangeTracker.Clear();

        IReadOnlyList<Prestamo> vencidos = repositorio.ObtenerActivosVencidosDe(solicitante, diaSiguiente);

        Assert.IsEmpty(vencidos);
    }

    [TestMethod]
    public void ObtenerTodosPorFechaDescendente_DosPrestamos_DevuelveElMasRecientePrimero()
    {
        repositorio.Agregar(CrearPrestamo());
        Prestamo masReciente = new Prestamo(solicitante, tipoEquipamiento, CantidadValida, fechaInicio.AddDays(1),
            new CalculadoraDiasHabiles([]));
        repositorio.Agregar(masReciente);
        contexto.ChangeTracker.Clear();

        IReadOnlyList<Prestamo> prestamos = repositorio.ObtenerTodosPorFechaDescendente();

        Assert.AreEqual(fechaInicio.AddDays(1), prestamos.First().FechaInicio);
    }

    [TestMethod]
    public void Actualizar_PrestamoRechazadoDespuesDeAgregarlo_GuardaElNuevoEstado()
    {
        Prestamo prestamo = CrearPrestamo();
        repositorio.Agregar(prestamo);
        prestamo.Rechazar(null, MotivoRechazo);

        repositorio.Actualizar(prestamo);
        contexto.ChangeTracker.Clear();

        Assert.AreEqual(EstadoPrestamo.Rechazado, contexto.Prestamos.Single().Estado);
    }

    [TestMethod]
    public void Actualizar_PrestamoAprobado_GuardaLasUnidadesComoPrestadas()
    {
        var unidad = new UnidadFisica(IdentificacionUnidad, "Depósito central", null);
        tipoEquipamiento.AgregarUnidadFisica(unidad);
        tipoEquipamiento.AprobacionPrevia = true;
        Prestamo prestamo = CrearPrestamo();
        repositorio.Agregar(prestamo);
        prestamo.Aprobar(CrearSupervisor(), [unidad]);

        repositorio.Actualizar(prestamo);
        contexto.ChangeTracker.Clear();

        Assert.AreEqual(EstadoUnidadFisica.Prestada, contexto.Set<UnidadFisica>().Single().Estado);
    }

    [TestMethod]
    public void Actualizar_PrestamoRechazadoNoTrackeado_GuardaElNuevoEstado()
    {
        Prestamo prestamo = CrearPrestamo();
        repositorio.Agregar(prestamo);
        contexto.ChangeTracker.Clear();
        prestamo.Rechazar(null, MotivoRechazo);

        repositorio.Actualizar(prestamo);
        contexto.ChangeTracker.Clear();

        Assert.AreEqual(EstadoPrestamo.Rechazado, contexto.Prestamos.Single().Estado);
    }

    [TestMethod]
    public void Actualizar_PrestamoAprobadoNoTrackeado_GuardaLasUnidadesComoPrestadas()
    {
        var unidad = new UnidadFisica(IdentificacionUnidad, "Depósito central", null);
        tipoEquipamiento.AgregarUnidadFisica(unidad);
        tipoEquipamiento.AprobacionPrevia = true;
        Usuario supervisor = CrearSupervisor();
        contexto.Add(supervisor);
        Prestamo prestamo = CrearPrestamo();
        repositorio.Agregar(prestamo);
        contexto.ChangeTracker.Clear();
        prestamo.Aprobar(supervisor, [unidad]);

        repositorio.Actualizar(prestamo);
        contexto.ChangeTracker.Clear();

        Assert.AreEqual(EstadoUnidadFisica.Prestada, contexto.Set<UnidadFisica>().Single().Estado);
    }

    [TestMethod]
    public void Actualizar_PrestamoActivoNoTrackeado_GuardaElNuevoEstadoSinDuplicarSusUnidades()
    {
        Prestamo prestamo = CrearPrestamoActivo();
        repositorio.Agregar(prestamo);
        contexto.ChangeTracker.Clear();
        prestamo.Devolver();

        repositorio.Actualizar(prestamo);
        contexto.ChangeTracker.Clear();

        Assert.AreEqual(EstadoPrestamo.Devuelto, contexto.Prestamos.Single().Estado);
    }

    [TestMethod]
    public void ExistenVigentesEnCatalogo_PrestamoSolicitadoDelCatalogo_DevuelveVerdadero()
    {
        repositorio.Agregar(CrearPrestamo());
        contexto.ChangeTracker.Clear();

        bool existen = repositorio.ExistenVigentesEnCatalogo(tipoEquipamiento.Catalogo!);

        Assert.IsTrue(existen);
    }

    [TestMethod]
    public void ExistenVigentesEnCatalogo_PrestamoRechazadoDelCatalogo_DevuelveFalso()
    {
        repositorio.Agregar(CrearPrestamoRechazado());
        contexto.ChangeTracker.Clear();

        bool existen = repositorio.ExistenVigentesEnCatalogo(tipoEquipamiento.Catalogo!);

        Assert.IsFalse(existen);
    }

    [TestMethod]
    public void ExistenVigentesEnCatalogo_PrestamoDevueltoDelCatalogo_DevuelveFalso()
    {
        Prestamo prestamo = CrearPrestamoActivo();
        prestamo.Devolver();
        repositorio.Agregar(prestamo);
        contexto.ChangeTracker.Clear();

        bool existen = repositorio.ExistenVigentesEnCatalogo(tipoEquipamiento.Catalogo!);

        Assert.IsFalse(existen);
    }

    [TestMethod]
    public void ExistenVigentesEnCatalogo_PrestamoSolicitadoDeOtroCatalogo_DevuelveFalso()
    {
        var otroCatalogo = new Catalogo { Nombre = "Audiovisual" };
        contexto.Catalogos.Add(otroCatalogo);
        repositorio.Agregar(CrearPrestamo());
        contexto.ChangeTracker.Clear();

        bool existen = repositorio.ExistenVigentesEnCatalogo(otroCatalogo);

        Assert.IsFalse(existen);
    }
}
