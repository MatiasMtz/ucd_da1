namespace UCD.Dominio.Usuarios.Tipos;

public class Estudiante : TipoUsuario
{
    private const int MaxUnidadesInicial = 2;

    private const int MaxPrestamosInicial = 2;

    private static readonly HashSet<Permiso> PermisosEstudiante =
    [
        Permiso.SolicitarPrestamo,
        Permiso.ConsultarCatalogo,
        Permiso.ConsultarEquipamientoDisponible,
        Permiso.RealizarDevolucion,
        Permiso.ConsultarSolicitudesPropias
    ];

    protected override IReadOnlySet<Permiso> Permisos => PermisosEstudiante;

    public Estudiante() : base(MaxUnidadesInicial, MaxPrestamosInicial)
    {
    }
}
