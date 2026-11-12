using UCD.Dominio.Equipamiento;
using UCD.Dominio.Prestamos;
using UCD.Dominio.Usuarios;
using UCD.Dominio.Usuarios.Tipos;
using UCD.Servicios.Excepciones;

namespace UCD.Servicios.Equipamiento;

public class ServicioCatalogos : IServicioCatalogos
{
    private readonly IRepositorioCatalogo repositorio;
    private readonly IRepositorioPrestamos repositorioPrestamos;

    public ServicioCatalogos(IRepositorioCatalogo repositorio, IRepositorioPrestamos repositorioPrestamos)
    {
        ValidarRepositorioNoNulo(repositorio);
        ValidarRepositorioPrestamosNoNulo(repositorioPrestamos);

        this.repositorio = repositorio;
        this.repositorioPrestamos = repositorioPrestamos;
    }

    public IReadOnlyList<Catalogo> Listar(Usuario solicitante)
    {
        ValidarPermiso(solicitante, Permiso.ConsultarCatalogo);
        return repositorio.ObtenerNoEliminados();
    }

    public void Crear(Usuario solicitante, string nombre)
    {
        ValidarPermiso(solicitante, Permiso.GestionarCatalogos);
        ValidarNombreDisponible(nombre);
        var catalogo = new Catalogo { Nombre = nombre };
        repositorio.Agregar(catalogo);
    }

    public void CambiarNombre(Usuario solicitante, Catalogo catalogo, string nombre)
    {
        ValidarPermiso(solicitante, Permiso.GestionarCatalogos);
        ValidarNuevoNombreDisponible(catalogo, nombre);
        catalogo.Nombre = nombre;
        repositorio.Actualizar(catalogo);
    }

    public void Eliminar(Usuario solicitante, Catalogo catalogo)
    {
        ValidarPermiso(solicitante, Permiso.GestionarCatalogos);
        ValidarSinPrestamosVigentes(catalogo);
        catalogo.Eliminar();
        repositorio.Actualizar(catalogo);
    }

    private void ValidarRepositorioNoNulo(IRepositorioCatalogo repositorio)
    {
        if (repositorio is null)
        {
            throw new RepositorioNuloExcepcion("El repositorio es obligatorio");
        }
    }

    private void ValidarRepositorioPrestamosNoNulo(IRepositorioPrestamos repositorioPrestamos)
    {
        if (repositorioPrestamos is null)
        {
            throw new RepositorioNuloExcepcion("El repositorio de préstamos es obligatorio");
        }
    }

    private void ValidarPermiso(Usuario solicitante, Permiso permiso)
    {
        if (solicitante is null)
        {
            throw new UsuarioNuloExcepcion("El usuario que realiza la operación es obligatorio");
        }

        if (!solicitante.TienePermiso(permiso))
        {
            throw new UsuarioNoAutorizadoExcepcion("El usuario no tiene permiso para esta operación");
        }
    }

    private void ValidarSinPrestamosVigentes(Catalogo catalogo)
    {
        if (repositorioPrestamos.ExistenVigentesEnCatalogo(catalogo))
        {
            throw new CatalogoConPrestamosVigentesExcepcion(
                "No se puede eliminar un catálogo con préstamos activos o en espera de autorización");
        }
    }

    private void ValidarNombreDisponible(string nombre)
    {
        if (repositorio.ExisteNombre(nombre))
        {
            throw new NombreCatalogoDuplicadoExcepcion("Ya existe un catálogo con ese nombre");
        }
    }

    private void ValidarNuevoNombreDisponible(Catalogo catalogo, string nombre)
    {
        if (!EsSuNombre(catalogo, nombre))
        {
            ValidarNombreDisponible(nombre);
        }
    }

    private bool EsSuNombre(Catalogo catalogo, string nombre)
    {
        return string.Equals(catalogo.Nombre, nombre, StringComparison.OrdinalIgnoreCase);
    }
}
