using UCD.Dominio.Usuarios;

namespace UCD.Dominio.Auditoria;

public interface IRepositorioAuditoria
{
    void Agregar(RegistroAuditoria registro);
    IReadOnlyList<RegistroAuditoria> Consultar(DateTime desde, DateTime hasta, Usuario? usuario);
}
