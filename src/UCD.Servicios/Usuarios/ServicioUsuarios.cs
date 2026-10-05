using UCD.Dominio.Usuarios;
using UCD.Servicios.Excepciones;

namespace UCD.Servicios.Usuarios;

public class ServicioUsuarios : IServicioUsuarios
{
    private readonly IRepositorioUsuarios repositorio;

    public ServicioUsuarios(IRepositorioUsuarios repositorio)
    {
        ValidarRepositorioNoNulo(repositorio);

        this.repositorio = repositorio;
    }

    public void ActualizarNombre(Usuario solicitante, Usuario usuario, string nombre)
    {
        usuario.ActualizarNombre(nombre);
    }

    private void ValidarRepositorioNoNulo(IRepositorioUsuarios repositorio)
    {
        if (repositorio is null)
        {
            throw new RepositorioNuloExcepcion("El repositorio es obligatorio");
        }
    }
}
