using Microsoft.EntityFrameworkCore;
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
        contexto.RegistrosAuditoria.Add(registro);
        contexto.SaveChanges();
    }

    public IReadOnlyList<RegistroAuditoria> Consultar(DateTime desde, DateTime hasta, Usuario? usuario)
    {
        var idUsuario = usuario?.Id;
        return contexto.RegistrosAuditoria
            .Include(registro => registro.Ejecutor)
            .Where(registro => registro.FechaHora >= desde && registro.FechaHora <= hasta)
            .Where(registro => idUsuario == null || (registro.Ejecutor != null && registro.Ejecutor.Id == idUsuario))
            .ToList();
    }
}
