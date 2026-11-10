namespace UCD.Dominio.Usuarios.Tipos;

public class Docente : TipoUsuario
{
    private const int MaxUnidadesInicial = 40;

    private const int MaxPrestamosInicial = 3;

    private static readonly HashSet<Permiso> PermisosDocente =
    [
        Permiso.SolicitarPrestamo,
        Permiso.ConsultarCatalogo,
        Permiso.ConsultarEquipamientoDisponible,
        Permiso.RealizarDevolucion,
        Permiso.ConsultarSolicitudesPropias,
        Permiso.ConsultarHistorico
    ];

    public override string Nombre => "Docente";

    protected override IReadOnlySet<Permiso> Permisos => PermisosDocente;

    protected override bool TopesConfigurables => true;

    public Docente() : base(MaxUnidadesInicial, MaxPrestamosInicial)
    {
    }
}
