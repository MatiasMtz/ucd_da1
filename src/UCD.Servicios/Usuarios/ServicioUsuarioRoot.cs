using UCD.Dominio.Usuarios;
using UCD.Dominio.Usuarios.Tipos;

namespace UCD.Servicios.Usuarios;

public class ServicioUsuarioRoot : IServicioUsuarioRoot
{
    public ServicioUsuarioRoot(IRepositorioUsuarios repositorioUsuarios, IRepositorioTiposUsuario repositorioTipos)
    {
    }

    public void CrearSiFalta()
    {
        throw new NotImplementedException();
    }
}
