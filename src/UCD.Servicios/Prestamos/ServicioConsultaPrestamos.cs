using UCD.Dominio.Prestamos;
using UCD.Dominio.Usuarios;
using UCD.Dominio.Usuarios.Tipos;
using UCD.Servicios.Excepciones;

namespace UCD.Servicios.Prestamos;

public class ServicioConsultaPrestamos : IServicioConsultaPrestamos
{
    private readonly IRepositorioPrestamos repositorio;

    public ServicioConsultaPrestamos(IRepositorioPrestamos repositorio)
    {
        ValidarRepositorioNoNulo(repositorio);

        this.repositorio = repositorio;
    }

    public IReadOnlyList<Prestamo> ConsultarEstados(Usuario usuario)
    {
        ValidarUsuarioNoNulo(usuario);
        ValidarPermiso(usuario);

        return repositorio.ObtenerTodos()
            .OrderByDescending(prestamo => prestamo.FechaInicio)
            .ToList();
    }

    private void ValidarUsuarioNoNulo(Usuario usuario)
    {
        if (usuario is null)
        {
            throw new UsuarioNuloExcepcion("El usuario es obligatorio");
        }
    }

    private void ValidarPermiso(Usuario usuario)
    {
        if (!usuario.TienePermiso(Permiso.ConsultarEstadoPrestamos))
        {
            throw new UsuarioNoAutorizadoExcepcion("El usuario no tiene permiso para consultar el estado de los préstamos");
        }
    }

    private void ValidarRepositorioNoNulo(IRepositorioPrestamos repositorio)
    {
        if (repositorio is null)
        {
            throw new RepositorioNuloExcepcion("El repositorio de préstamos es obligatorio");
        }
    }
}
