using UCD.Dominio.Auditoria;
using UCD.Dominio.Usuarios;
using UCD.Dominio.Usuarios.Tipos;
using UCD.Servicios.Excepciones;
using UCD.Servicios.Tiempo;

namespace UCD.Servicios.Auditoria;

public class ServicioAuditoria : IServicioAuditoria, IServicioConsultaAuditoria
{
    private readonly IRepositorioAuditoria repositorio;
    private readonly IReloj reloj;

    public ServicioAuditoria(IRepositorioAuditoria repositorio, IReloj reloj)
    {
        ValidarRepositorioNoNulo(repositorio);
        ValidarRelojNoNulo(reloj);
        this.repositorio = repositorio;
        this.reloj = reloj;
    }

    public void Registrar(Usuario? ejecutor, string accion)
    {
        repositorio.Agregar(new RegistroAuditoria(reloj.Ahora, ejecutor, accion));
    }

    public IReadOnlyList<RegistroAuditoria> Consultar(Usuario solicitante, DateTime desde, DateTime hasta, Usuario? usuario)
    {
        ValidarPuedeConsultarLog(solicitante);
        ValidarRangoDeFechas(desde, hasta);
        var registrosEnOrdenCronologico = repositorio.Consultar(InicioDelDia(desde), FinDelDia(hasta), usuario);
        return DelMasRecienteAlMasAntiguo(registrosEnOrdenCronologico);
    }

    private void ValidarPuedeConsultarLog(Usuario solicitante)
    {
        if (solicitante is null)
        {
            throw new UsuarioNuloExcepcion("El usuario que realiza la operación es obligatorio");
        }

        if (!solicitante.TienePermiso(Permiso.ConsultarLogAuditoria))
        {
            throw new UsuarioNoAutorizadoExcepcion("El usuario no tiene permiso para consultar el log de auditoría");
        }
    }

    private DateTime InicioDelDia(DateTime fecha)
    {
        return fecha.Date;
    }

    private DateTime FinDelDia(DateTime fecha)
    {
        return fecha.Date.AddDays(1).AddTicks(-1);
    }

    private List<RegistroAuditoria> DelMasRecienteAlMasAntiguo(IReadOnlyList<RegistroAuditoria> registros)
    {
        var resultado = new List<RegistroAuditoria>();
        for (var posicion = registros.Count - 1; posicion >= 0; posicion--)
        {
            resultado.Add(registros[posicion]);
        }

        return resultado;
    }

    private void ValidarRepositorioNoNulo(IRepositorioAuditoria repositorio)
    {
        if (repositorio is null)
        {
            throw new RepositorioNuloExcepcion("El repositorio de auditoría es obligatorio");
        }
    }

    private void ValidarRelojNoNulo(IReloj reloj)
    {
        if (reloj is null)
        {
            throw new RelojNuloExcepcion("El servicio de auditoría necesita un reloj");
        }
    }

    private void ValidarRangoDeFechas(DateTime desde, DateTime hasta)
    {
        if (hasta < desde)
        {
            throw new RangoDeFechasInvalidoExcepcion("La fecha de fin no puede ser anterior a la de inicio");
        }
    }
}
