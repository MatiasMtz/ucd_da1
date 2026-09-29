namespace UCD.Dominio.Usuarios.Tipos;

public class Estudiante : TipoUsuario
{
    private static readonly HashSet<Permiso> PermisosEstudiante =
    [
        Permiso.SolicitarPrestamo,
        Permiso.ConsultarCatalogo,
        Permiso.ConsultarEquipamientoDisponible,
        Permiso.RealizarDevolucion,
        Permiso.ConsultarSolicitudesPropias
    ];

    protected override IReadOnlySet<Permiso> Permisos => PermisosEstudiante;

    public override int MaxUnidadesPorPrestamo => 2;

    public override int MaxPrestamosConcurrentes => 2;
}
