using UCD.Dominio.Equipamiento;
using UCD.Dominio.Excepciones;
using UCD.Dominio.Usuarios;
using UCD.Dominio.Usuarios.Tipos;

namespace UCD.Dominio.Prestamos;

public class Prestamo
{
    private const int CantidadMinima = 1;

    private readonly List<UnidadFisica> unidadesAsignadas = new();

    public int Id { get; private set; }
    public Usuario Solicitante { get; private set; }
    public TipoEquipamiento TipoEquipamiento { get; private set; }
    public Catalogo? Catalogo => TipoEquipamiento.Catalogo;
    public int Cantidad { get; private set; }
    public DateTime FechaInicio { get; private set; }
    public DateTime FechaEsperadaDevolucion { get; private set; }
    public EstadoPrestamo Estado { get; private set; }
    public Usuario? Resolutor { get; private set; }
    public string? MotivoRechazo { get; private set; }
    public IReadOnlyList<UnidadFisica> UnidadesAsignadas => unidadesAsignadas;

    private Prestamo()
    {
        Solicitante = null!;
        TipoEquipamiento = null!;
    }

    public Prestamo(Usuario solicitante, TipoEquipamiento tipoEquipamiento, int cantidad, DateTime fechaInicio, CalculadoraDiasHabiles calculadora)
    {
        ValidarSolicitante(solicitante);
        ValidarTipoEquipamiento(tipoEquipamiento);
        ValidarSolicitanteHabilitado(solicitante);
        ValidarTipoEquipamientoActivo(tipoEquipamiento);
        ValidarCatalogoNoEliminado(tipoEquipamiento);
        ValidarCantidad(cantidad, solicitante);
        ValidarFechaInicio(fechaInicio);
        ValidarCalculadora(calculadora);
        Solicitante = solicitante;
        TipoEquipamiento = tipoEquipamiento;
        Cantidad = cantidad;
        FechaInicio = fechaInicio;
        FechaEsperadaDevolucion = calculadora.SumarDiasHabiles(fechaInicio, tipoEquipamiento.DuracionMaximaDias);
        Estado = EstadoPrestamo.Solicitado;
    }

    public void Aprobar(Usuario resolutor, IReadOnlyList<UnidadFisica> unidades)
    {
        ValidarQueEsteSolicitado();
        ValidarQueRequieraAprobacion();
        ValidarResolutor(resolutor);
        ValidarSolicitanteHabilitado(Solicitante);
        ValidarUnidades(unidades);

        Resolutor = resolutor;
        PrestarUnidades(unidades);
        Estado = EstadoPrestamo.Activo;
    }

    public void Rechazar(Usuario? resolutor, string motivo)
    {
        ValidarQueEsteSolicitado();
        ValidarMotivoRechazo(motivo);

        if (resolutor is not null)
        {
            ValidarResolutorHabilitado(resolutor);
        }

        Resolutor = resolutor;
        MotivoRechazo = motivo;
        Estado = EstadoPrestamo.Rechazado;
    }

    public void AsignarUnidades(IReadOnlyList<UnidadFisica> unidades)
    {
        ValidarQueEsteSolicitado();
        ValidarQueNoRequieraAprobacion();
        ValidarUnidades(unidades);

        PrestarUnidades(unidades);
        Estado = EstadoPrestamo.Activo;
    }

    public void Devolver()
    {
        ValidarQueEsteActivo();

        Estado = EstadoPrestamo.Devuelto;
    }

    public bool EstaVencido(DateTime ahora)
    {
        return EstaActivo() && ahora.Date > FechaEsperadaDevolucion.Date;
    }

    public bool EstaVigente()
    {
        return Estado != EstadoPrestamo.Rechazado && Estado != EstadoPrestamo.Devuelto;
    }

    public bool EstaActivo()
    {
        return Estado == EstadoPrestamo.Activo;
    }

    private void ValidarSolicitante(Usuario solicitante)
    {
        if (solicitante is null)
        {
            throw new SolicitanteNuloExcepcion("El préstamo debe tener un usuario solicitante");
        }
    }

    private void ValidarTipoEquipamiento(TipoEquipamiento tipoEquipamiento)
    {
        if (tipoEquipamiento is null)
        {
            throw new TipoEquipamientoNuloExcepcion("El préstamo debe tener un tipo de equipamiento");
        }
    }

    private void ValidarSolicitanteHabilitado(Usuario solicitante)
    {
        if (!solicitante.TienePermiso(Permiso.SolicitarPrestamo))
        {
            throw new UsuarioNoHabilitadoExcepcion("El usuario no está habilitado para solicitar préstamos");
        }
    }

    private void ValidarTipoEquipamientoActivo(TipoEquipamiento tipoEquipamiento)
    {
        if (!tipoEquipamiento.EstaActivo())
        {
            throw new TipoEquipamientoDiscontinuadoExcepcion("No se pueden solicitar préstamos de un tipo de equipamiento discontinuado");
        }
    }

    private void ValidarCatalogoNoEliminado(TipoEquipamiento tipoEquipamiento)
    {
        if (tipoEquipamiento.EstaEnCatalogoEliminado())
        {
            throw new CatalogoEliminadoExcepcion("No se pueden solicitar préstamos de un catálogo eliminado");
        }
    }

    private void ValidarCantidad(int cantidad, Usuario solicitante)
    {
        ValidarCantidadMinima(cantidad);
        ValidarCantidadMaxima(cantidad, solicitante);
    }

    private void ValidarCantidadMinima(int cantidad)
    {
        if (cantidad < CantidadMinima)
        {
            throw new CantidadInvalidaExcepcion($"La cantidad de unidades solicitadas debe ser al menos {CantidadMinima}");
        }
    }

    private void ValidarCantidadMaxima(int cantidad, Usuario solicitante)
    {
        if (!solicitante.PuedeSolicitarUnidades(cantidad))
        {
            throw new CantidadInvalidaExcepcion("La cantidad de unidades solicitadas supera el máximo permitido para su tipo de usuario");
        }
    }

    private void ValidarFechaInicio(DateTime fechaInicio)
    {
        if (fechaInicio == default)
        {
            throw new FechaInicioInvalidaExcepcion("El préstamo debe tener una fecha de inicio");
        }
    }

    private void ValidarCalculadora(CalculadoraDiasHabiles calculadora)
    {
        if (calculadora is null)
        {
            throw new CalculadoraDiasHabilesNulaExcepcion("El préstamo necesita una calculadora de días hábiles");
        }
    }

    private void ValidarResolutor(Usuario resolutor)
    {
        if (resolutor is null)
        {
            throw new ResolutorNuloExcepcion("El préstamo debe tener el usuario que lo aprueba");
        }

        ValidarResolutorHabilitado(resolutor);
    }

    private void ValidarResolutorHabilitado(Usuario resolutor)
    {
        if (!resolutor.TienePermiso(Permiso.AprobarPrestamo))
        {
            throw new UsuarioNoHabilitadoExcepcion("El usuario no está habilitado para aprobar o rechazar préstamos");
        }
    }

    private void ValidarQueEsteSolicitado()
    {
        if (Estado != EstadoPrestamo.Solicitado)
        {
            throw new CambioDeEstadoInvalidoExcepcion("La operación solo es válida para un préstamo solicitado");
        }
    }

    private void ValidarQueEsteActivo()
    {
        if (Estado != EstadoPrestamo.Activo)
        {
            throw new CambioDeEstadoInvalidoExcepcion("Solo se puede devolver un préstamo activo");
        }
    }

    private void ValidarQueRequieraAprobacion()
    {
        if (!TipoEquipamiento.AprobacionPrevia)
        {
            throw new CambioDeEstadoInvalidoExcepcion("El tipo de equipamiento no requiere aprobación previa");
        }
    }

    private void ValidarQueNoRequieraAprobacion()
    {
        if (TipoEquipamiento.AprobacionPrevia)
        {
            throw new CambioDeEstadoInvalidoExcepcion("El tipo de equipamiento requiere aprobación previa");
        }
    }

    private void ValidarUnidades(IReadOnlyList<UnidadFisica> unidades)
    {
        ValidarUnidadesNoNulas(unidades);
        ValidarCantidadDeUnidades(unidades);
        ValidarUnidadesDelTipo(unidades);
        ValidarUnidadesSinRepetir(unidades);
        ValidarUnidadesDisponibles(unidades);
    }

    private void ValidarUnidadesNoNulas(IReadOnlyList<UnidadFisica> unidades)
    {
        if (unidades is null)
        {
            throw new UnidadFisicaNulaExcepcion("Se deben indicar las unidades asignadas");
        }
    }

    private void ValidarCantidadDeUnidades(IReadOnlyList<UnidadFisica> unidades)
    {
        if (unidades.Count != Cantidad)
        {
            throw new CantidadInvalidaExcepcion("La cantidad de unidades asignadas debe coincidir con la solicitada");
        }
    }

    private void ValidarUnidadesDelTipo(IReadOnlyList<UnidadFisica> unidades)
    {
        if (unidades.Any(unidad => !TipoEquipamiento.TieneUnidadFisica(unidad)))
        {
            throw new UnidadFisicaInvalidaExcepcion("Las unidades asignadas deben ser del tipo de equipamiento solicitado");
        }
    }

    private void ValidarUnidadesSinRepetir(IReadOnlyList<UnidadFisica> unidades)
    {
        if (unidades.Distinct().Count() != unidades.Count)
        {
            throw new UnidadFisicaInvalidaExcepcion("No se puede asignar la misma unidad más de una vez");
        }
    }

    private void ValidarUnidadesDisponibles(IReadOnlyList<UnidadFisica> unidades)
    {
        if (unidades.Any(unidad => unidad.Estado != EstadoUnidadFisica.Disponible))
        {
            throw new CambioDeEstadoInvalidoExcepcion("Solo se pueden asignar unidades disponibles");
        }
    }

    private void PrestarUnidades(IReadOnlyList<UnidadFisica> unidades)
    {
        foreach (var unidad in unidades)
        {
            unidad.Prestar();
        }

        unidadesAsignadas.AddRange(unidades);
    }

    private void ValidarMotivoRechazo(string motivo)
    {
        if (string.IsNullOrWhiteSpace(motivo))
        {
            throw new MotivoRechazoInvalidoExcepcion("El motivo de rechazo es obligatorio");
        }
    }
}
