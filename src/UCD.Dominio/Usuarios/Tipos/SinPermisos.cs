namespace UCD.Dominio.Usuarios.Tipos;

public class SinPermisos : TipoUsuario
{
    private static readonly HashSet<Permiso> NingunPermiso = [];

    protected override IReadOnlySet<Permiso> Permisos => NingunPermiso;

    public override int MaxUnidadesPorPrestamo => 0;

    public override int MaxPrestamosConcurrentes => 0;
}
