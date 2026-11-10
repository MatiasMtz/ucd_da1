using UCD.Dominio.Auditoria;
using UCD.Dominio.Usuarios;

namespace UCD.Persistencia.Auditoria;

public class RepositorioAuditoriaEnMemoria : IRepositorioAuditoria
{
    private readonly List<RegistroAuditoria> registros = new List<RegistroAuditoria>();

    public void Agregar(RegistroAuditoria registro)
    {
        registros.Add(registro);
    }

    public IReadOnlyList<RegistroAuditoria> Consultar(DateTime desde, DateTime hasta, Usuario? usuario)
    {
        return registros
            .Where(registro => registro.FechaHora >= desde && registro.FechaHora <= hasta)
            .Where(registro => usuario is null || registro.Ejecutor == usuario)
            .ToList();
    }
}
