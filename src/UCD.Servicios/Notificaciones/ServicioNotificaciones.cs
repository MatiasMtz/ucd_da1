using UCD.Dominio.Notificaciones;
using UCD.Dominio.Prestamos;
using UCD.Dominio.Usuarios;
using UCD.Servicios.Tiempo;

namespace UCD.Servicios.Notificaciones;

public class ServicioNotificaciones : IServicioNotificaciones
{
    public ServicioNotificaciones(IRepositorioNotificaciones repositorio, IRepositorioPrestamos repositorioPrestamos,
        IReloj reloj)
    {
    }

    public void GenerarVencimientos(Usuario usuario)
    {
    }
}
