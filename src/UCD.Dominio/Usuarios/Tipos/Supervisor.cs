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
        Permiso.ConsultarCatalogo
    ];

    protected override IReadOnlySet<Permiso> Permisos => PermisosSupervisor;

    protected override bool TopesConfigurables => false;

    public Supervisor() : base(SinPrestamos, SinPrestamos)
    {
    }
}
