namespace UCD.Dominio.Usuarios.Tipos;

public class Docente : TipoUsuario
{
    private static readonly HashSet<Permiso> PermisosDocente =
    [
        Permiso.SolicitarPrestamo,
        Permiso.ConsultarCatalogo,
        Permiso.ConsultarEquipamientoDisponible,
        Permiso.RealizarDevolucion,
        Permiso.ConsultarSolicitudesPropias,
        Permiso.ConsultarHistorico
    ];

    protected override IReadOnlySet<Permiso> Permisos => PermisosDocente;

    public override int MaxUnidadesPorPrestamo => 40;

    public override int MaxPrestamosConcurrentes => 3;
}
