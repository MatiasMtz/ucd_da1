using UCD.Dominio.Auditoria;
using UCD.Dominio.Equipamiento;
using UCD.Dominio.Excepciones;
using UCD.Dominio.Historial;
using UCD.Dominio.Prestamos;
using UCD.Dominio.Usuarios;
using UCD.Dominio.Usuarios.Tipos;
using UCD.Servicios.Auditoria;
using UCD.Servicios.Excepciones;
using UCD.Servicios.Notificaciones;
using UCD.Servicios.Tiempo;

namespace UCD.Servicios.Prestamos;

public class ServicioPrestamos : IServicioPrestamos
{
    private const string MotivoTopeDeUnidades = "Solicitud rechazada: se supera el máximo de unidades del catálogo";
    private const Usuario? Sistema = null;

    private readonly IRepositorioPrestamos repositorio;
    private readonly IRepositorioMovimientos repositorioMovimientos;
    private readonly IServicioNotificaciones servicioNotificaciones;
    private readonly IServicioAuditoria servicioAuditoria;
    private readonly CalculadoraDiasHabiles calculadora;
    private readonly IReloj reloj;

    public ServicioPrestamos(IRepositorioPrestamos repositorio, IRepositorioMovimientos repositorioMovimientos,
        IServicioNotificaciones servicioNotificaciones, IServicioAuditoria servicioAuditoria,
        CalculadoraDiasHabiles calculadora, IReloj reloj)
    {
        ValidarRepositorioNoNulo(repositorio);
        ValidarRepositorioMovimientosNoNulo(repositorioMovimientos);
        ValidarServicioNotificacionesNoNulo(servicioNotificaciones);
        ValidarServicioAuditoriaNoNulo(servicioAuditoria);
        ValidarCalculadoraNoNula(calculadora);
        ValidarRelojNoNulo(reloj);
        this.repositorio = repositorio;
        this.repositorioMovimientos = repositorioMovimientos;
        this.servicioNotificaciones = servicioNotificaciones;
        this.servicioAuditoria = servicioAuditoria;
        this.calculadora = calculadora;
        this.reloj = reloj;
    }

    public Prestamo Solicitar(Usuario solicitante, TipoEquipamiento tipoEquipamiento, int cantidad)
    {
        var prestamo = new Prestamo(solicitante, tipoEquipamiento, cantidad, reloj.Ahora, calculadora);
        ValidarLimitePrestamos(solicitante);
        ValidarLimiteUnidades(prestamo);
        repositorio.Agregar(prestamo);
        repositorioMovimientos.Agregar(new MovimientoSolicitud(prestamo.FechaInicio, prestamo));
        servicioAuditoria.Registrar(solicitante, AccionesAuditoria.SolicitudPrestamo);

        if (!tipoEquipamiento.AprobacionPrevia)
        {
            AsignarUnidadesORechazar(prestamo, tipoEquipamiento, cantidad);
        }

        return prestamo;
    }

    public void Aprobar(Prestamo prestamo, Usuario resolutor)
    {
        ValidarPrestamoNoNulo(prestamo);
        ValidarResolutorNoNulo(resolutor);
        ValidarPermiso(resolutor, Permiso.AprobarPrestamo);

        AprobarORechazarAutomaticamente(prestamo, resolutor);
    }

    public void Rechazar(Prestamo prestamo, Usuario resolutor, string motivo)
    {
        ValidarPrestamoNoNulo(prestamo);
        ValidarResolutorNoNulo(resolutor);
        prestamo.Rechazar(resolutor, motivo);
        repositorio.Actualizar(prestamo);
        repositorioMovimientos.Agregar(new MovimientoRechazo(reloj.Ahora, prestamo, resolutor));
        servicioNotificaciones.NotificarRechazo(prestamo);
        servicioAuditoria.Registrar(resolutor, AccionesAuditoria.RechazoPrestamo);
    }

    public IReadOnlyList<Prestamo> ListarPendientesDeAprobacion(Usuario resolutor)
    {
        ValidarResolutorNoNulo(resolutor);
        ValidarPermiso(resolutor, Permiso.AprobarPrestamo);

        return repositorio.ObtenerEnEstado(EstadoPrestamo.Solicitado);
    }

    public IReadOnlyList<Prestamo> ListarDeSolicitante(Usuario solicitante)
    {
        ValidarSolicitanteNoNulo(solicitante);
        ValidarPermiso(solicitante, Permiso.ConsultarSolicitudesPropias);

        return repositorio.ObtenerDeSolicitante(solicitante);
    }

    public int ContarPrestamosVigentes(Usuario solicitante)
    {
        return VigentesDe(solicitante).Count();
    }

    public int ContarUnidadesActivas(Usuario solicitante, Catalogo? catalogo)
    {
        return VigentesDe(solicitante)
            .Where(prestamo => prestamo.EstaActivo() && prestamo.Catalogo == catalogo)
            .Sum(prestamo => prestamo.Cantidad);
    }

    private IEnumerable<Prestamo> VigentesDe(Usuario solicitante)
    {
        return repositorio.ObtenerVigentesDe(solicitante);
    }

    private void AprobarORechazarAutomaticamente(Prestamo prestamo, Usuario resolutor)
    {
        if (SuperaElTopeDeUnidades(prestamo))
        {
            RechazarIntentoDeAprobacion(prestamo, resolutor, MotivoTopeDeUnidades);
            return;
        }

        if (!HayUnidadesSuficientes(prestamo.TipoEquipamiento, prestamo.Cantidad))
        {
            RechazarIntentoDeAprobacion(prestamo, resolutor,
                MotivoSinUnidades(prestamo.TipoEquipamiento, prestamo.Cantidad));
            return;
        }

        prestamo.Aprobar(resolutor, SeleccionarUnidadesDisponibles(prestamo.TipoEquipamiento, prestamo.Cantidad));
        repositorio.Actualizar(prestamo);
        repositorioMovimientos.Agregar(new MovimientoAprobacion(reloj.Ahora, prestamo, resolutor));
        servicioNotificaciones.NotificarAprobacion(prestamo);
        RegistrarMovimientosDePrestamo(prestamo, resolutor);
        servicioAuditoria.Registrar(resolutor, AccionesAuditoria.AprobacionPrestamo);
        servicioAuditoria.Registrar(resolutor, AccionesAuditoria.ActivacionPrestamo);
    }

    private void AsignarUnidadesORechazar(Prestamo prestamo, TipoEquipamiento tipoEquipamiento, int cantidad)
    {
        if (!HayUnidadesSuficientes(tipoEquipamiento, cantidad))
        {
            RechazarAutomaticamente(prestamo, MotivoSinUnidades(tipoEquipamiento, cantidad));
            return;
        }

        prestamo.AsignarUnidades(SeleccionarUnidadesDisponibles(tipoEquipamiento, cantidad));
        repositorio.Actualizar(prestamo);
        RegistrarMovimientosDePrestamo(prestamo, null);
        servicioAuditoria.Registrar(Sistema, AccionesAuditoria.ActivacionPrestamo);
    }

    private void RechazarIntentoDeAprobacion(Prestamo prestamo, Usuario resolutor, string motivo)
    {
        servicioAuditoria.Registrar(resolutor, AccionesAuditoria.IntentoAprobacionPrestamo);
        RechazarAutomaticamente(prestamo, motivo);
    }

    private void RechazarAutomaticamente(Prestamo prestamo, string motivo)
    {
        prestamo.Rechazar(null, motivo);
        repositorio.Actualizar(prestamo);
        repositorioMovimientos.Agregar(new MovimientoRechazo(reloj.Ahora, prestamo, null));
        servicioNotificaciones.NotificarRechazo(prestamo);
        servicioAuditoria.Registrar(Sistema, AccionesAuditoria.RechazoPrestamo);
    }

    private void RegistrarMovimientosDePrestamo(Prestamo prestamo, Usuario? resolutor)
    {
        DateTime ahora = reloj.Ahora;
        foreach (UnidadFisica unidad in prestamo.UnidadesAsignadas)
        {
            repositorioMovimientos.Agregar(new MovimientoPrestamo(ahora, prestamo, resolutor, unidad));
        }
    }

    private List<UnidadFisica> SeleccionarUnidadesDisponibles(TipoEquipamiento tipoEquipamiento, int cantidad)
    {
        return tipoEquipamiento.UnidadesFisicasEn(EstadoUnidadFisica.Disponible).Take(cantidad).ToList();
    }

    private string MotivoSinUnidades(TipoEquipamiento tipoEquipamiento, int cantidad)
    {
        int disponibles = tipoEquipamiento.CantidadUnidadesEn(EstadoUnidadFisica.Disponible);
        return "Solicitud rechazada: no hay unidades suficientes disponibles " +
               $"(solicitadas: {cantidad}, disponibles: {disponibles})";
    }

    private bool HayUnidadesSuficientes(TipoEquipamiento tipoEquipamiento, int cantidad)
    {
        return tipoEquipamiento.CantidadUnidadesEn(EstadoUnidadFisica.Disponible) >= cantidad;
    }

    private void ValidarLimitePrestamos(Usuario solicitante)
    {
        int prestamosVigentes = ContarPrestamosVigentes(solicitante);

        if (!solicitante.PuedeTenerOtroPrestamo(prestamosVigentes))
        {
            throw new LimitePrestamosAlcanzadoExcepcion("El usuario alcanzó el máximo de préstamos concurrentes");
        }
    }

    private bool SuperaElTopeDeUnidades(Prestamo prestamo)
    {
        int unidadesAcumuladas = ContarUnidadesActivas(prestamo.Solicitante, prestamo.Catalogo) + prestamo.Cantidad;
        return !prestamo.Solicitante.PuedeSolicitarUnidades(unidadesAcumuladas);
    }

    private void ValidarLimiteUnidades(Prestamo prestamo)
    {
        if (SuperaElTopeDeUnidades(prestamo))
        {
            throw new LimiteUnidadesAlcanzadoExcepcion("El usuario superaría el máximo de unidades del catálogo");
        }
    }

    private void ValidarServicioNotificacionesNoNulo(IServicioNotificaciones servicioNotificaciones)
    {
        if (servicioNotificaciones is null)
        {
            throw new ServicioNuloExcepcion("El servicio de notificaciones no puede ser nulo");
        }
    }

    private void ValidarServicioAuditoriaNoNulo(IServicioAuditoria servicioAuditoria)
    {
        if (servicioAuditoria is null)
        {
            throw new ServicioNuloExcepcion("El servicio de auditoría no puede ser nulo");
        }
    }

    private void ValidarPrestamoNoNulo(Prestamo prestamo)
    {
        if (prestamo is null)
        {
            throw new PrestamoNuloExcepcion("El préstamo no puede ser nulo");
        }
    }

    private void ValidarSolicitanteNoNulo(Usuario solicitante)
    {
        if (solicitante is null)
        {
            throw new SolicitanteNuloExcepcion("El préstamo debe tener un solicitante");
        }
    }

    private void ValidarPermiso(Usuario usuario, Permiso permiso)
    {
        if (!usuario.TienePermiso(permiso))
        {
            throw new UsuarioNoAutorizadoExcepcion("El usuario no tiene permisos para esta operación");
        }
    }

    private void ValidarResolutorNoNulo(Usuario resolutor)
    {
        if (resolutor is null)
        {
            throw new ResolutorNuloExcepcion("El préstamo debe tener el usuario que lo aprueba o rechaza");
        }
    }

    private void ValidarRepositorioNoNulo(IRepositorioPrestamos repositorio)
    {
        if (repositorio is null)
        {
            throw new RepositorioNuloExcepcion("El repositorio de préstamos no puede ser nulo");
        }
    }

    private void ValidarCalculadoraNoNula(CalculadoraDiasHabiles calculadora)
    {
        if (calculadora is null)
        {
            throw new CalculadoraDiasHabilesNulaExcepcion("El servicio de préstamos necesita una calculadora de días hábiles");
        }
    }

    private void ValidarRelojNoNulo(IReloj reloj)
    {
        if (reloj is null)
        {
            throw new RelojNuloExcepcion("El servicio de préstamos necesita un reloj");
        }
    }

    private void ValidarRepositorioMovimientosNoNulo(IRepositorioMovimientos repositorioMovimientos)
    {
        if (repositorioMovimientos is null)
        {
            throw new RepositorioNuloExcepcion("El repositorio de movimientos es obligatorio");
        }
    }
}
