using UCD.Dominio.Excepciones;

namespace UCD.Dominio.Usuarios.Tipos;

public abstract class TipoUsuario
{
    private const int LargoMaximoDescripcion = 100;

    protected abstract IReadOnlySet<Permiso> Permisos { get; }

    public abstract int MaxUnidadesPorPrestamo { get; }

    public abstract int MaxPrestamosConcurrentes { get; }

    public string? Descripcion { get; private set; }

    public bool TienePermiso(Permiso permiso)
    {
        return Permisos.Contains(permiso);
    }

    public void ActualizarDescripcion(string descripcion)
    {
        ValidarDescripcionNoNula(descripcion);
        ValidarDescripcionNoVacia(descripcion);
        ValidarLargoMaximoDescripcion(descripcion);
        Descripcion = descripcion;
    }

    private void ValidarDescripcionNoNula(string descripcion)
    {
        if (descripcion is null)
        {
            throw new DescripcionTipoUsuarioInvalidaExcepcion("La descripción es obligatoria");
        }
    }

    private void ValidarDescripcionNoVacia(string descripcion)
    {
        if (string.IsNullOrWhiteSpace(descripcion))
        {
            throw new DescripcionTipoUsuarioInvalidaExcepcion("La descripción no puede estar vacía");
        }
    }

    private void ValidarLargoMaximoDescripcion(string descripcion)
    {
        if (descripcion.Length > LargoMaximoDescripcion)
        {
            throw new DescripcionTipoUsuarioInvalidaExcepcion(
                $"La descripción puede tener hasta {LargoMaximoDescripcion} caracteres");
        }
    }
}
