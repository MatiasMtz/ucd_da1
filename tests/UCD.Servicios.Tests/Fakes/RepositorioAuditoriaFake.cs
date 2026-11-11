using UCD.Dominio.Auditoria;
using UCD.Dominio.Usuarios;

namespace UCD.Servicios.Tests.Fakes;

public class RepositorioAuditoriaFake : IRepositorioAuditoria
{
    private readonly List<RegistroAuditoria> registros = new List<RegistroAuditoria>();

    public IReadOnlyList<RegistroAuditoria> Registros => registros;

    public void Agregar(RegistroAuditoria registro)
    {
        registros.Add(registro);
    }

    public IReadOnlyList<RegistroAuditoria> Consultar(DateTime desde, DateTime hasta, Usuario? usuario)
    {
        var resultado = new List<RegistroAuditoria>();
        foreach (var registro in registros)
        {
            if (EstaEnElRango(registro, desde, hasta) && EsDelUsuario(registro, usuario))
            {
                resultado.Add(registro);
            }
        }

        return resultado;
    }

    private bool EstaEnElRango(RegistroAuditoria registro, DateTime desde, DateTime hasta)
    {
        return registro.FechaHora >= desde && registro.FechaHora <= hasta;
    }

    private bool EsDelUsuario(RegistroAuditoria registro, Usuario? usuario)
    {
        return usuario is null || registro.Ejecutor == usuario;
    }
}
