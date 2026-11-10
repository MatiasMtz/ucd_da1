using UCD.Dominio.Auditoria;
using UCD.Dominio.Usuarios;

namespace UCD.Persistencia.Auditoria;

public class RepositorioAuditoriaEnMemoria : IRepositorioAuditoria
{
    public void Agregar(RegistroAuditoria registro)
    {
    }

    public IReadOnlyList<RegistroAuditoria> Consultar(DateTime desde, DateTime hasta, Usuario? usuario)
    {
        return new List<RegistroAuditoria>();
    }
}
