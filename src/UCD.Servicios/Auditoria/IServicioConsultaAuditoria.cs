using UCD.Dominio.Auditoria;
using UCD.Dominio.Usuarios;

namespace UCD.Servicios.Auditoria;

public interface IServicioConsultaAuditoria
{
    IReadOnlyList<RegistroAuditoria> Consultar(Usuario solicitante, DateTime desde, DateTime hasta, Usuario? usuario);
}
