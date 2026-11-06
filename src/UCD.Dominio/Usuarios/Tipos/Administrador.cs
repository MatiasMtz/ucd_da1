namespace UCD.Dominio.Usuarios.Tipos;

public class Administrador : TipoUsuario
{
    private static readonly HashSet<Permiso> TodosLosPermisos = [..Enum.GetValues<Permiso>()];

    protected override IReadOnlySet<Permiso> Permisos => TodosLosPermisos;

    protected override bool TopesConfigurables => false;

    public Administrador() : base(SinLimite, SinLimite)
    {
    }
}
