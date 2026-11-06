namespace UCD.Dominio.Usuarios.Tipos;

public class SinPermisos : TipoUsuario
{
    private static readonly HashSet<Permiso> NingunPermiso = [];

    protected override IReadOnlySet<Permiso> Permisos => NingunPermiso;

    protected override bool TopesConfigurables => false;

    public SinPermisos() : base(SinPrestamos, SinPrestamos)
    {
    }
}
