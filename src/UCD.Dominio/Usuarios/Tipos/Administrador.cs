namespace UCD.Dominio.Usuarios.Tipos;

public class Administrador : TipoUsuario
{
    private static readonly HashSet<Permiso> TodosLosPermisos = [..Enum.GetValues<Permiso>()];

    public override string Nombre => "Administrador";

    protected override IReadOnlySet<Permiso> Permisos => TodosLosPermisos;

    public Administrador() : base(SinLimite, SinLimite)
    {
    }
}
