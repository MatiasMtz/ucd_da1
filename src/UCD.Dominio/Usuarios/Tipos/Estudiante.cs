namespace UCD.Dominio.Usuarios.Tipos;

public class Estudiante : TipoUsuario
{
    private static readonly HashSet<Permiso> PermisosEstudiante =
    [
        Permiso.SolicitarPrestamo
    ];

    protected override IReadOnlySet<Permiso> Permisos => PermisosEstudiante;

    public override int MaxUnidadesPorPrestamo => 2;

    public int MaxPrestamosConcurrentes => 2;
}
