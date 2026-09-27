namespace UCD.Dominio.Usuarios.Tipos;

public abstract class TipoUsuario
{
    protected abstract IReadOnlySet<Permiso> Permisos { get; }

    public virtual bool TienePermiso(Permiso permiso)
    {
        return Permisos.Contains(permiso);
    }
}
