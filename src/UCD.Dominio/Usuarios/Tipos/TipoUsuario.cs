namespace UCD.Dominio.Usuarios.Tipos;

public abstract class TipoUsuario
{
    protected abstract IReadOnlySet<Permiso> Permisos { get; }

    public abstract int MaxUnidadesPorPrestamo { get; }

    public abstract int MaxPrestamosConcurrentes { get; }

    public bool TienePermiso(Permiso permiso)
    {
        return Permisos.Contains(permiso);
    }
}
