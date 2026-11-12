using UCD.Dominio.Usuarios;
using UCD.Dominio.Usuarios.Tipos;

namespace UCD.Servicios.Usuarios;

public class ServicioUsuarioRoot : IServicioUsuarioRoot
{
    private readonly IRepositorioUsuarios repositorioUsuarios;

    public ServicioUsuarioRoot(IRepositorioUsuarios repositorioUsuarios, IRepositorioTiposUsuario repositorioTipos)
    {
        this.repositorioUsuarios = repositorioUsuarios;
    }

    public void CrearSiFalta()
    {
        repositorioUsuarios.Agregar(new Usuario("11111111", "Root", "Sistema", "root@ucd.edu.uy", "Root1234"));
    }
}
