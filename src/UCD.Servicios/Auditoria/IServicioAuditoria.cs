using UCD.Dominio.Usuarios;

namespace UCD.Servicios.Auditoria;

public interface IServicioAuditoria
{
    void Registrar(Usuario? ejecutor, string accion);
}
