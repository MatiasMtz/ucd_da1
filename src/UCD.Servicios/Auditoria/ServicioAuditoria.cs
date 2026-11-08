using UCD.Dominio.Auditoria;
using UCD.Dominio.Usuarios;
using UCD.Servicios.Excepciones;
using UCD.Servicios.Tiempo;

namespace UCD.Servicios.Auditoria;

public class ServicioAuditoria : IServicioAuditoria
{
    private readonly IRepositorioAuditoria repositorio;
    private readonly IReloj reloj;

    public ServicioAuditoria(IRepositorioAuditoria repositorio, IReloj reloj)
    {
        ValidarRepositorioNoNulo(repositorio);
        this.repositorio = repositorio;
        this.reloj = reloj;
    }

    public void Registrar(Usuario? ejecutor, string accion)
    {
        repositorio.Agregar(new RegistroAuditoria(reloj.Ahora, ejecutor, accion));
    }

    private void ValidarRepositorioNoNulo(IRepositorioAuditoria repositorio)
    {
        if (repositorio is null)
        {
            throw new RepositorioNuloExcepcion("El repositorio de auditoría es obligatorio");
        }
    }
}
