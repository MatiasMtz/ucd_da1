using UCD.Dominio.Usuarios;

namespace UCD.Dominio.Auditoria;

public class RegistroAuditoria
{
    public RegistroAuditoria(DateTime fechaHora, Usuario? ejecutor, string accion)
    {
        FechaHora = fechaHora;
        Accion = accion;
    }

    public DateTime FechaHora { get; private set; }

    public Usuario? Ejecutor { get; private set; }

    public string Accion { get; private set; } = null!;

    public bool EsDelSistema => false;
}
