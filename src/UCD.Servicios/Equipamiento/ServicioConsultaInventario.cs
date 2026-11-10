using UCD.Dominio.Equipamiento;
using UCD.Dominio.Excepciones;
using UCD.Dominio.Usuarios;
using UCD.Dominio.Usuarios.Tipos;
using UCD.Servicios.Excepciones;

namespace UCD.Servicios.Equipamiento;

public class ServicioConsultaInventario : IServicioConsultaInventario
{
    public InventarioDeEquipamiento ConsultarPorTipo(Usuario usuario, TipoEquipamiento tipoEquipamiento)
    {
        ValidarUsuarioNoNulo(usuario);
        ValidarTipoEquipamientoNoNulo(tipoEquipamiento);
        ValidarPermisoDeInventario(usuario);

        return new InventarioDeEquipamiento(tipoEquipamiento);
    }

    public IReadOnlyList<InventarioDeEquipamiento> ConsultarPorCategoria(Usuario usuario, Catalogo catalogo,
        Categoria categoria)
    {
        ValidarUsuarioNoNulo(usuario);
        ValidarCatalogoNoNulo(catalogo);
        ValidarPermisoDeInventario(usuario);

        return InventariosDe(catalogo, categoria);
    }

    private IReadOnlyList<InventarioDeEquipamiento> InventariosDe(Catalogo catalogo, Categoria categoria)
    {
        return catalogo.TiposEquipamiento
            .Where(tipoEquipamiento => tipoEquipamiento.Categoria == categoria)
            .OrderBy(tipoEquipamiento => tipoEquipamiento.Nombre)
            .Select(tipoEquipamiento => new InventarioDeEquipamiento(tipoEquipamiento))
            .ToList();
    }

    private void ValidarTipoEquipamientoNoNulo(TipoEquipamiento tipoEquipamiento)
    {
        if (tipoEquipamiento is null)
        {
            throw new TipoEquipamientoNuloExcepcion("El tipo de equipamiento es obligatorio");
        }
    }

    private void ValidarUsuarioNoNulo(Usuario usuario)
    {
        if (usuario is null)
        {
            throw new UsuarioNuloExcepcion("El usuario es obligatorio");
        }
    }

    private void ValidarPermisoDeInventario(Usuario usuario)
    {
        if (!usuario.TienePermiso(Permiso.ConsultarInventario))
        {
            throw new UsuarioNoAutorizadoExcepcion("El usuario no tiene permiso para consultar el inventario");
        }
    }

    private void ValidarCatalogoNoNulo(Catalogo catalogo)
    {
        if (catalogo is null)
        {
            throw new CatalogoNuloExcepcion("El catálogo es obligatorio");
        }
    }
}
