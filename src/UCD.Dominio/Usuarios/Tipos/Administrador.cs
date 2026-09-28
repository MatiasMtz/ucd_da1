namespace UCD.Dominio.Usuarios.Tipos;

public class Administrador : TipoUsuario
{
    private static readonly HashSet<Permiso> TodosLosPermisos = [..Enum.GetValues<Permiso>()];

    protected override IReadOnlySet<Permiso> Permisos => TodosLosPermisos;

    public override int MaxUnidadesPorPrestamo => 40;

    public override int MaxPrestamosConcurrentes => 0;
}
