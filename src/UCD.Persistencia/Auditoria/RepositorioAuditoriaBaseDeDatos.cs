using UCD.Dominio.Auditoria;
using UCD.Dominio.Usuarios;

namespace UCD.Persistencia.Auditoria;

public class RepositorioAuditoriaBaseDeDatos : IRepositorioAuditoria
{
    private readonly ContextoUCD contexto;

    public RepositorioAuditoriaBaseDeDatos(ContextoUCD contexto)
    {
        this.contexto = contexto;
    }

    public void Agregar(RegistroAuditoria registro)
    {
    }

    public IReadOnlyList<RegistroAuditoria> Consultar(DateTime desde, DateTime hasta, Usuario? usuario)
    {
        return new List<RegistroAuditoria>();
    }
}
