using UCD.Dominio.Auditoria;
using UCD.Dominio.Usuarios;

namespace UCD.Servicios.Tests.Fakes;

public class RepositorioAuditoriaFake : IRepositorioAuditoria
{
    private readonly List<RegistroAuditoria> registros = [];

    public IReadOnlyList<RegistroAuditoria> Registros => registros;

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
