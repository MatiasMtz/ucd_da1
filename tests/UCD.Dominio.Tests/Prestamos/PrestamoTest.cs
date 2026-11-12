using UCD.Dominio.Equipamiento;
using UCD.Dominio.Excepciones;
using UCD.Dominio.Prestamos;
using UCD.Dominio.Usuarios;
using UCD.Dominio.Usuarios.Tipos;

namespace UCD.Dominio.Tests.Prestamos;

[TestClass]
public class PrestamoTest
{
    private const int CantidadValida = 2;
    private const string MotivoValido = "No hay equipos para esa fecha";

    private Usuario solicitante = null!;
    private Usuario supervisor = null!;
    private TipoEquipamiento tipoEquipamiento = null!;
    private DateTime fechaInicio;
    private CalculadoraDiasHabiles calculadora = null!;

    [TestInitialize]
    public void Inicializar()
    {
        solicitante = new Usuario("12345672", "Juan", "Pérez", "juan@ucd.edu.uy", "Clave1234");
        solicitante.CambiarTipo(new Docente());

        tipoEquipamiento = new TipoEquipamiento
        {
            Nombre = "Notebook",
            DuracionMaximaDias = 5,
            Categoria = Categoria.Computacion
        };

        fechaInicio = new DateTime(2026, 10, 5, 10, 0, 0);
        calculadora = new CalculadoraDiasHabiles([]);

        supervisor = new Usuario("23456783", "Ana", "Gómez", "ana@ucd.edu.uy", "Clave1234");
        supervisor.CambiarTipo(new Supervisor());
    }

    private Prestamo CrearPrestamoConAprobacionPrevia()
    {
        tipoEquipamiento.AprobacionPrevia = true;
        return new Prestamo(solicitante, tipoEquipamiento, CantidadValida, fechaInicio, calculadora);
    }

    private List<UnidadFisica> CrearUnidadesDisponibles(int cantidad)
    {
        var unidades = Enumerable.Range(1, cantidad)
            .Select(numero => new UnidadFisica($"EQP-{numero:D4}", "Depósito central", null))
            .ToList();

        foreach (var unidad in unidades)
        {
            tipoEquipamiento.AgregarUnidadFisica(unidad);
        }

        return unidades;
    }

    [TestMethod]
    public void Constructor_DatosValidos_EstadoEsSolicitado()
    {
        var prestamo = new Prestamo(solicitante, tipoEquipamiento, CantidadValida, fechaInicio, calculadora);

        Assert.AreEqual(EstadoPrestamo.Solicitado, prestamo.Estado);
    }

    [TestMethod]
    public void Constructor_DatosValidos_AsignaSolicitante()
    {
        var prestamo = new Prestamo(solicitante, tipoEquipamiento, CantidadValida, fechaInicio, calculadora);

        Assert.AreSame(solicitante, prestamo.Solicitante);
    }

    [TestMethod]
    public void Constructor_DatosValidos_AsignaTipoEquipamiento()
    {
        var prestamo = new Prestamo(solicitante, tipoEquipamiento, CantidadValida, fechaInicio, calculadora);

        Assert.AreSame(tipoEquipamiento, prestamo.TipoEquipamiento);
    }

    [TestMethod]
    public void Constructor_DatosValidos_AsignaCantidad()
    {
        var prestamo = new Prestamo(solicitante, tipoEquipamiento, CantidadValida, fechaInicio, calculadora);

        Assert.AreEqual(CantidadValida, prestamo.Cantidad);
    }

    [TestMethod]
    public void Constructor_DatosValidos_AsignaFechaInicio()
    {
        var prestamo = new Prestamo(solicitante, tipoEquipamiento, CantidadValida, fechaInicio, calculadora);

        Assert.AreEqual(fechaInicio, prestamo.FechaInicio);
    }

    [TestMethod]
    public void Constructor_DatosValidos_CalculaFechaEsperadaDevolucionEnDiasHabiles()
    {
        var prestamo = new Prestamo(solicitante, tipoEquipamiento, CantidadValida, fechaInicio, calculadora);

        Assert.AreEqual(new DateTime(2026, 10, 12), prestamo.FechaEsperadaDevolucion);
    }

    [TestMethod]
    public void Constructor_SolicitanteNulo_LanzaSolicitanteNuloExcepcion()
    {
        Usuario solicitanteNulo = null!;

        Assert.ThrowsExactly<SolicitanteNuloExcepcion>(
            () => new Prestamo(solicitanteNulo, tipoEquipamiento, CantidadValida, fechaInicio, calculadora));
    }

    [TestMethod]
    public void Constructor_TipoEquipamientoNulo_LanzaTipoEquipamientoNuloExcepcion()
    {
        TipoEquipamiento tipoNulo = null!;

        Assert.ThrowsExactly<TipoEquipamientoNuloExcepcion>(
            () => new Prestamo(solicitante, tipoNulo, CantidadValida, fechaInicio, calculadora));
    }

    [TestMethod]
    public void Constructor_SolicitanteDesactivado_LanzaUsuarioNoHabilitadoExcepcion()
    {
        solicitante.Desactivar();

        Assert.ThrowsExactly<UsuarioNoHabilitadoExcepcion>(
            () => new Prestamo(solicitante, tipoEquipamiento, CantidadValida, fechaInicio, calculadora));
    }

    [TestMethod]
    public void Constructor_SolicitanteSinPermisos_LanzaUsuarioNoHabilitadoExcepcion()
    {
        solicitante.CambiarTipo(new SinPermisos());

        Assert.ThrowsExactly<UsuarioNoHabilitadoExcepcion>(
            () => new Prestamo(solicitante, tipoEquipamiento, CantidadValida, fechaInicio, calculadora));
    }

    [TestMethod]
    public void Constructor_SolicitanteSupervisor_LanzaUsuarioNoHabilitadoExcepcion()
    {
        solicitante.CambiarTipo(new Supervisor());

        Assert.ThrowsExactly<UsuarioNoHabilitadoExcepcion>(
            () => new Prestamo(solicitante, tipoEquipamiento, CantidadValida, fechaInicio, calculadora));
    }

    [TestMethod]
    public void Constructor_TipoEquipamientoDiscontinuado_LanzaTipoEquipamientoDiscontinuadoExcepcion()
    {
        tipoEquipamiento.Discontinuar();

        Assert.ThrowsExactly<TipoEquipamientoDiscontinuadoExcepcion>(
            () => new Prestamo(solicitante, tipoEquipamiento, CantidadValida, fechaInicio, calculadora));
    }

    [TestMethod]
    public void Constructor_TipoDeUnCatalogoEliminado_LanzaCatalogoEliminadoExcepcion()
    {
        var catalogo = new Catalogo { Nombre = "Audiovisuales" };
        catalogo.AgregarTipoEquipamiento(tipoEquipamiento);
        catalogo.Eliminar();

        Assert.ThrowsExactly<CatalogoEliminadoExcepcion>(
            () => new Prestamo(solicitante, tipoEquipamiento, CantidadValida, fechaInicio, calculadora));
    }

    [TestMethod]
    public void Constructor_CantidadCero_LanzaCantidadInvalidaExcepcion()
    {
        Assert.ThrowsExactly<CantidadInvalidaExcepcion>(
            () => new Prestamo(solicitante, tipoEquipamiento, 0, fechaInicio, calculadora));
    }

    [TestMethod]
    public void Constructor_CantidadMayorAlMaximoDelDocente_LanzaCantidadInvalidaExcepcion()
    {
        Assert.ThrowsExactly<CantidadInvalidaExcepcion>(
            () => new Prestamo(solicitante, tipoEquipamiento, 41, fechaInicio, calculadora));
    }

    [TestMethod]
    public void Constructor_CantidadIgualAlMaximoDelDocente_AsignaCantidad()
    {
        var prestamo = new Prestamo(solicitante, tipoEquipamiento, 40, fechaInicio, calculadora);

        Assert.AreEqual(40, prestamo.Cantidad);
    }

    [TestMethod]
    public void Constructor_CantidadMayorAlMaximoDelEstudiante_LanzaCantidadInvalidaExcepcion()
    {
        solicitante.CambiarTipo(new Estudiante());

        Assert.ThrowsExactly<CantidadInvalidaExcepcion>(
            () => new Prestamo(solicitante, tipoEquipamiento, 3, fechaInicio, calculadora));
    }

    [TestMethod]
    public void Aprobar_PrestamoSolicitado_EstadoEsActivo()
    {
        var prestamo = CrearPrestamoConAprobacionPrevia();

        prestamo.Aprobar(supervisor, CrearUnidadesDisponibles(CantidadValida));

        Assert.AreEqual(EstadoPrestamo.Activo, prestamo.Estado);
    }

    [TestMethod]
    public void Aprobar_PrestamoSolicitado_AsignaResolutor()
    {
        var prestamo = CrearPrestamoConAprobacionPrevia();

        prestamo.Aprobar(supervisor, CrearUnidadesDisponibles(CantidadValida));

        Assert.AreSame(supervisor, prestamo.Resolutor);
    }

    [TestMethod]
    public void Aprobar_PrestamoSolicitado_AsignaUnidades()
    {
        var prestamo = CrearPrestamoConAprobacionPrevia();
        var unidades = CrearUnidadesDisponibles(CantidadValida);

        prestamo.Aprobar(supervisor, unidades);

        CollectionAssert.AreEqual(unidades, prestamo.UnidadesAsignadas.ToList());
    }

    [TestMethod]
    public void Aprobar_PrestamoSolicitado_UnidadesQuedanPrestadas()
    {
        var prestamo = CrearPrestamoConAprobacionPrevia();
        var unidades = CrearUnidadesDisponibles(CantidadValida);

        prestamo.Aprobar(supervisor, unidades);

        Assert.IsTrue(unidades.All(unidad => unidad.Estado == EstadoUnidadFisica.Prestada));
    }

    [TestMethod]
    public void Aprobar_ResolutorNulo_LanzaResolutorNuloExcepcion()
    {
        var prestamo = CrearPrestamoConAprobacionPrevia();
        Usuario resolutorNulo = null!;

        Assert.ThrowsExactly<ResolutorNuloExcepcion>(
            () => prestamo.Aprobar(resolutorNulo, CrearUnidadesDisponibles(CantidadValida)));
    }

    [TestMethod]
    public void Aprobar_ResolutorSinPermisoDeAprobar_LanzaUsuarioNoHabilitadoExcepcion()
    {
        var prestamo = CrearPrestamoConAprobacionPrevia();

        Assert.ThrowsExactly<UsuarioNoHabilitadoExcepcion>(
            () => prestamo.Aprobar(solicitante, CrearUnidadesDisponibles(CantidadValida)));
    }

    [TestMethod]
    public void Aprobar_SolicitanteDesactivadoDespuesDeSolicitar_LanzaUsuarioNoHabilitadoExcepcion()
    {
        var prestamo = CrearPrestamoConAprobacionPrevia();
        solicitante.Desactivar();

        Assert.ThrowsExactly<UsuarioNoHabilitadoExcepcion>(
            () => prestamo.Aprobar(supervisor, CrearUnidadesDisponibles(CantidadValida)));
    }

    [TestMethod]
    public void Aprobar_PrestamoYaActivo_LanzaCambioDeEstadoInvalidoExcepcion()
    {
        var prestamo = CrearPrestamoConAprobacionPrevia();
        prestamo.Aprobar(supervisor, CrearUnidadesDisponibles(CantidadValida));

        Assert.ThrowsExactly<CambioDeEstadoInvalidoExcepcion>(
            () => prestamo.Aprobar(supervisor, CrearUnidadesDisponibles(CantidadValida)));
    }

    [TestMethod]
    public void Aprobar_TipoSinAprobacionPrevia_LanzaCambioDeEstadoInvalidoExcepcion()
    {
        var prestamo = new Prestamo(solicitante, tipoEquipamiento, CantidadValida, fechaInicio, calculadora);

        Assert.ThrowsExactly<CambioDeEstadoInvalidoExcepcion>(
            () => prestamo.Aprobar(supervisor, CrearUnidadesDisponibles(CantidadValida)));
    }

    [TestMethod]
    public void Aprobar_CantidadDeUnidadesDistintaALaSolicitada_LanzaCantidadInvalidaExcepcion()
    {
        var prestamo = CrearPrestamoConAprobacionPrevia();

        Assert.ThrowsExactly<CantidadInvalidaExcepcion>(
            () => prestamo.Aprobar(supervisor, CrearUnidadesDisponibles(CantidadValida - 1)));
    }

    [TestMethod]
    public void Aprobar_UnaUnidadNoDisponible_NoPrestaNingunaUnidad()
    {
        var prestamo = CrearPrestamoConAprobacionPrevia();
        var unidades = CrearUnidadesDisponibles(CantidadValida);
        unidades[1].EnviarAMantenimiento();

        Assert.ThrowsExactly<CambioDeEstadoInvalidoExcepcion>(
            () => prestamo.Aprobar(supervisor, unidades));
        Assert.AreEqual(EstadoUnidadFisica.Disponible, unidades[0].Estado);
    }

    [TestMethod]
    public void AsignarUnidades_TipoSinAprobacionPrevia_EstadoEsActivo()
    {
        var prestamo = new Prestamo(solicitante, tipoEquipamiento, CantidadValida, fechaInicio, calculadora);

        prestamo.AsignarUnidades(CrearUnidadesDisponibles(CantidadValida));

        Assert.AreEqual(EstadoPrestamo.Activo, prestamo.Estado);
    }

    [TestMethod]
    public void AsignarUnidades_TipoSinAprobacionPrevia_AsignaUnidadesPrestadas()
    {
        var prestamo = new Prestamo(solicitante, tipoEquipamiento, CantidadValida, fechaInicio, calculadora);
        var unidades = CrearUnidadesDisponibles(CantidadValida);

        prestamo.AsignarUnidades(unidades);

        CollectionAssert.AreEqual(unidades, prestamo.UnidadesAsignadas.ToList());
        Assert.IsTrue(unidades.All(unidad => unidad.Estado == EstadoUnidadFisica.Prestada));
    }

    [TestMethod]
    public void AsignarUnidades_TipoConAprobacionPrevia_LanzaCambioDeEstadoInvalidoExcepcion()
    {
        var prestamo = CrearPrestamoConAprobacionPrevia();

        Assert.ThrowsExactly<CambioDeEstadoInvalidoExcepcion>(
            () => prestamo.AsignarUnidades(CrearUnidadesDisponibles(CantidadValida)));
    }

    [TestMethod]
    public void AsignarUnidades_PrestamoYaActivo_LanzaCambioDeEstadoInvalidoExcepcion()
    {
        var prestamo = new Prestamo(solicitante, tipoEquipamiento, CantidadValida, fechaInicio, calculadora);
        prestamo.AsignarUnidades(CrearUnidadesDisponibles(CantidadValida));

        Assert.ThrowsExactly<CambioDeEstadoInvalidoExcepcion>(
            () => prestamo.AsignarUnidades(CrearUnidadesDisponibles(CantidadValida)));
    }

    [TestMethod]
    public void AsignarUnidades_CantidadDeUnidadesDistintaALaSolicitada_LanzaCantidadInvalidaExcepcion()
    {
        var prestamo = new Prestamo(solicitante, tipoEquipamiento, CantidadValida, fechaInicio, calculadora);

        Assert.ThrowsExactly<CantidadInvalidaExcepcion>(
            () => prestamo.AsignarUnidades(CrearUnidadesDisponibles(CantidadValida - 1)));
    }

    [TestMethod]
    public void EstaVencido_ActivoDespuesDeLaFechaEsperada_DevuelveVerdadero()
    {
        var prestamo = new Prestamo(solicitante, tipoEquipamiento, CantidadValida, fechaInicio, calculadora);
        prestamo.AsignarUnidades(CrearUnidadesDisponibles(CantidadValida));

        var vencido = prestamo.EstaVencido(prestamo.FechaEsperadaDevolucion.AddDays(1));

        Assert.IsTrue(vencido);
    }

    [TestMethod]
    public void EstaVencido_ActivoAlFinalDelDiaDeLaFechaEsperada_DevuelveFalso()
    {
        var prestamo = new Prestamo(solicitante, tipoEquipamiento, CantidadValida, fechaInicio, calculadora);
        prestamo.AsignarUnidades(CrearUnidadesDisponibles(CantidadValida));

        var vencido = prestamo.EstaVencido(prestamo.FechaEsperadaDevolucion.AddHours(23));

        Assert.IsFalse(vencido);
    }

    [TestMethod]
    public void EstaVencido_DevueltoDespuesDeLaFechaEsperada_DevuelveFalso()
    {
        var prestamo = new Prestamo(solicitante, tipoEquipamiento, CantidadValida, fechaInicio, calculadora);
        prestamo.AsignarUnidades(CrearUnidadesDisponibles(CantidadValida));
        prestamo.Devolver();

        var vencido = prestamo.EstaVencido(prestamo.FechaEsperadaDevolucion.AddDays(1));

        Assert.IsFalse(vencido);
    }

    [TestMethod]
    public void Rechazar_PrestamoSolicitado_EstadoEsRechazado()
    {
        var prestamo = CrearPrestamoConAprobacionPrevia();

        prestamo.Rechazar(supervisor, MotivoValido);

        Assert.AreEqual(EstadoPrestamo.Rechazado, prestamo.Estado);
    }

    [TestMethod]
    public void Rechazar_PrestamoSolicitado_AsignaResolutor()
    {
        var prestamo = CrearPrestamoConAprobacionPrevia();

        prestamo.Rechazar(supervisor, MotivoValido);

        Assert.AreSame(supervisor, prestamo.Resolutor);
    }

    [TestMethod]
    public void Rechazar_PrestamoSolicitado_AsignaMotivoRechazo()
    {
        var prestamo = CrearPrestamoConAprobacionPrevia();

        prestamo.Rechazar(supervisor, MotivoValido);

        Assert.AreEqual(MotivoValido, prestamo.MotivoRechazo);
    }

    [TestMethod]
    public void Rechazar_SinResolutor_ResolutorEsNulo()
    {
        var prestamo = new Prestamo(solicitante, tipoEquipamiento, CantidadValida, fechaInicio, calculadora);

        prestamo.Rechazar(null, MotivoValido);

        Assert.IsNull(prestamo.Resolutor);
    }

    [TestMethod]
    public void Rechazar_MotivoVacio_LanzaMotivoRechazoInvalidoExcepcion()
    {
        var prestamo = CrearPrestamoConAprobacionPrevia();

        Assert.ThrowsExactly<MotivoRechazoInvalidoExcepcion>(
            () => prestamo.Rechazar(supervisor, " "));
    }

    [TestMethod]
    public void Rechazar_ResolutorSinPermisoDeAprobar_LanzaUsuarioNoHabilitadoExcepcion()
    {
        var prestamo = CrearPrestamoConAprobacionPrevia();

        Assert.ThrowsExactly<UsuarioNoHabilitadoExcepcion>(
            () => prestamo.Rechazar(solicitante, MotivoValido));
    }

    [TestMethod]
    public void Rechazar_PrestamoActivo_LanzaCambioDeEstadoInvalidoExcepcion()
    {
        var prestamo = new Prestamo(solicitante, tipoEquipamiento, CantidadValida, fechaInicio, calculadora);
        prestamo.AsignarUnidades(CrearUnidadesDisponibles(CantidadValida));

        Assert.ThrowsExactly<CambioDeEstadoInvalidoExcepcion>(
            () => prestamo.Rechazar(supervisor, MotivoValido));
    }

    [TestMethod]
    public void AsignarUnidades_UnidadesNulas_LanzaUnidadFisicaNulaExcepcion()
    {
        var prestamo = new Prestamo(solicitante, tipoEquipamiento, CantidadValida, fechaInicio, calculadora);
        List<UnidadFisica> unidadesNulas = null!;

        Assert.ThrowsExactly<UnidadFisicaNulaExcepcion>(() => prestamo.AsignarUnidades(unidadesNulas));
    }

    [TestMethod]
    public void Constructor_FechaInicioSinValor_LanzaFechaInicioInvalidaExcepcion()
    {
        var fechaSinValor = default(DateTime);

        Assert.ThrowsExactly<FechaInicioInvalidaExcepcion>(
            () => new Prestamo(solicitante, tipoEquipamiento, CantidadValida, fechaSinValor, calculadora));
    }

    [TestMethod]
    public void AsignarUnidades_UnidadDeOtroTipoDeEquipamiento_LanzaUnidadFisicaInvalidaExcepcion()
    {
        var prestamo = new Prestamo(solicitante, tipoEquipamiento, CantidadValida, fechaInicio, calculadora);
        var unidades = CrearUnidadesDisponibles(CantidadValida - 1);
        unidades.Add(new UnidadFisica("EQP-0999", "Depósito central", null));

        Assert.ThrowsExactly<UnidadFisicaInvalidaExcepcion>(() => prestamo.AsignarUnidades(unidades));
    }

    [TestMethod]
    public void AsignarUnidades_UnidadRepetida_LanzaUnidadFisicaInvalidaExcepcion()
    {
        var prestamo = new Prestamo(solicitante, tipoEquipamiento, CantidadValida, fechaInicio, calculadora);
        var unidad = CrearUnidadesDisponibles(1)[0];
        var unidadesRepetidas = new List<UnidadFisica> { unidad, unidad };

        Assert.ThrowsExactly<UnidadFisicaInvalidaExcepcion>(() => prestamo.AsignarUnidades(unidadesRepetidas));
    }

    [TestMethod]
    public void Constructor_CalculadoraNula_LanzaCalculadoraDiasHabilesNulaExcepcion()
    {
        CalculadoraDiasHabiles calculadoraNula = null!;

        Assert.ThrowsExactly<CalculadoraDiasHabilesNulaExcepcion>(
            () => new Prestamo(solicitante, tipoEquipamiento, CantidadValida, fechaInicio, calculadoraNula));
    }

    [TestMethod]
    public void Constructor_FeriadoAlDiaSiguiente_FechaEsperadaSalteaElFeriado()
    {
        var calculadoraConFeriados = new CalculadoraDiasHabiles([new DateTime(2026, 10, 6)]);
        tipoEquipamiento.DuracionMaximaDias = 1;

        var prestamo = new Prestamo(solicitante, tipoEquipamiento, CantidadValida, fechaInicio, calculadoraConFeriados);

        Assert.AreEqual(new DateTime(2026, 10, 7), prestamo.FechaEsperadaDevolucion);
    }

    [TestMethod]
    public void Devolver_PrestamoActivo_EstadoEsDevuelto()
    {
        var prestamo = new Prestamo(solicitante, tipoEquipamiento, CantidadValida, fechaInicio, calculadora);
        prestamo.AsignarUnidades(CrearUnidadesDisponibles(CantidadValida));

        prestamo.Devolver();

        Assert.AreEqual(EstadoPrestamo.Devuelto, prestamo.Estado);
    }

    [TestMethod]
    public void Devolver_PrestamoSolicitado_LanzaCambioDeEstadoInvalidoExcepcion()
    {
        var prestamo = CrearPrestamoConAprobacionPrevia();

        Assert.ThrowsExactly<CambioDeEstadoInvalidoExcepcion>(() => prestamo.Devolver());
    }

    [TestMethod]
    public void EstaVigente_PrestamoSolicitado_RetornaTrue()
    {
        var prestamo = CrearPrestamoConAprobacionPrevia();

        Assert.IsTrue(prestamo.EstaVigente());
    }

    [TestMethod]
    public void EstaVigente_PrestamoRechazado_RetornaFalse()
    {
        var prestamo = CrearPrestamoConAprobacionPrevia();
        prestamo.Rechazar(supervisor, MotivoValido);

        Assert.IsFalse(prestamo.EstaVigente());
    }

    [TestMethod]
    public void EstaVigente_PrestamoDevuelto_RetornaFalse()
    {
        var prestamo = new Prestamo(solicitante, tipoEquipamiento, CantidadValida, fechaInicio, calculadora);
        prestamo.AsignarUnidades(CrearUnidadesDisponibles(CantidadValida));
        prestamo.Devolver();

        Assert.IsFalse(prestamo.EstaVigente());
    }

    [TestMethod]
    public void EstaActivo_PrestamoActivo_RetornaTrue()
    {
        var prestamo = new Prestamo(solicitante, tipoEquipamiento, CantidadValida, fechaInicio, calculadora);
        prestamo.AsignarUnidades(CrearUnidadesDisponibles(CantidadValida));

        Assert.IsTrue(prestamo.EstaActivo());
    }

    [TestMethod]
    public void EstaActivo_PrestamoSolicitado_RetornaFalse()
    {
        var prestamo = CrearPrestamoConAprobacionPrevia();

        Assert.IsFalse(prestamo.EstaActivo());
    }
}
