using UCD.Dominio.Auditoria;
using UCD.Dominio.Usuarios;
using UCD.Servicios.Tiempo;

namespace UCD.Servicios.Auditoria;

public class ServicioAuditoria : IServicioAuditoria
{
    public ServicioAuditoria(IRepositorioAuditoria repositorio, IReloj reloj)
    {
    }

    public void Registrar(Usuario? ejecutor, string accion)
    {
    }
}
