using UCD.Dominio.Excepciones;
using UCD.Dominio.Usuarios;

namespace UCD.Dominio.Auditoria;

public class RegistroAuditoria
{
    private const string FormatoIso8601 = "s";

    private const string NombreSistema = "Sistema";

    private RegistroAuditoria()
    {
    }

    public RegistroAuditoria(DateTime fechaHora, Usuario? ejecutor, string accion)
    {
        ValidarFechaHora(fechaHora);
        ValidarAccion(accion);
        FechaHora = fechaHora;
        Ejecutor = ejecutor;
        Accion = accion;
    }

    public int Id { get; private set; }

    public DateTime FechaHora { get; private set; }

    public Usuario? Ejecutor { get; private set; }

    public string Accion { get; private set; } = null!;

    public bool EsDelSistema => Ejecutor is null;

    public string FechaHoraIso8601 => FechaHora.ToString(FormatoIso8601);

    public string NombreEjecutor
    {
        get
        {
            if (Ejecutor is null)
            {
                return NombreSistema;
            }

            return Ejecutor.Nombre + " " + Ejecutor.Apellido;
        }
    }

    private void ValidarFechaHora(DateTime fechaHora)
    {
        if (fechaHora == default)
        {
            throw new DatosInvalidosExcepcion("El registro de auditoría debe tener fecha y hora");
        }
    }

    private void ValidarAccion(string accion)
    {
        if (string.IsNullOrWhiteSpace(accion))
        {
            throw new DatosInvalidosExcepcion("El registro de auditoría debe indicar la acción");
        }
    }
}
