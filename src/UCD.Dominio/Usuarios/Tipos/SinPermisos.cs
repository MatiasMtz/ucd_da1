namespace UCD.Dominio.Usuarios.Tipos;

public class SinPermisos : TipoUsuario
{
    private static readonly HashSet<Permiso> NingunPermiso = [];

    public override string Nombre => "Sin permisos";

    protected override IReadOnlySet<Permiso> Permisos => NingunPermiso;

    public SinPermisos() : base(SinPrestamos, SinPrestamos)
    {
    }
}
