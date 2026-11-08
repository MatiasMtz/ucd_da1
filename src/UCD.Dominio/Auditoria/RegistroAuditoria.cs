using UCD.Dominio.Excepciones;
using UCD.Dominio.Usuarios;

namespace UCD.Dominio.Auditoria;

public class RegistroAuditoria
{
    public RegistroAuditoria(DateTime fechaHora, Usuario? ejecutor, string accion)
    {
        ValidarFechaHora(fechaHora);
        ValidarAccion(accion);
        FechaHora = fechaHora;
        Ejecutor = ejecutor;
        Accion = accion;
    }

    public DateTime FechaHora { get; private set; }

    public Usuario? Ejecutor { get; private set; }

    public string Accion { get; private set; } = null!;

    public bool EsDelSistema => Ejecutor is null;

    public string FechaHoraIso8601 => string.Empty;

    public string NombreEjecutor => string.Empty;

    private void ValidarFechaHora(DateTime fechaHora)
    {
        if (fechaHora == default)
        {
            throw new RegistroAuditoriaInvalidoExcepcion("El registro de auditoría debe tener fecha y hora");
        }
    }

    private void ValidarAccion(string accion)
    {
        if (string.IsNullOrWhiteSpace(accion))
        {
            throw new RegistroAuditoriaInvalidoExcepcion("El registro de auditoría debe indicar la acción");
        }
    }
}
