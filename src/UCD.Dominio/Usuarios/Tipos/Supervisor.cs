namespace UCD.Dominio.Usuarios.Tipos;

public class Supervisor : TipoUsuario
{
    private static readonly HashSet<Permiso> PermisosSupervisor =
    [
        Permiso.AprobarPrestamo,
        Permiso.GestionarTiposEquipamiento,
        Permiso.GestionarUnidadesFisicas,
        Permiso.RegistrarDevolucion,
        Permiso.ConsultarEstadoPrestamos,
        Permiso.ConsultarHistorico,
        Permiso.ConsultarInventario,
        Permiso.ConsultarCatalogo,
        Permiso.GestionarCatalogos,
        Permiso.ExportarHistorico
    ];

    protected override IReadOnlySet<Permiso> Permisos => PermisosSupervisor;

    public Supervisor() : base(SinPrestamos, SinPrestamos)
    {
    }
}
