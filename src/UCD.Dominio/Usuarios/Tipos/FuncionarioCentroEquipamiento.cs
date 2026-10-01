namespace UCD.Dominio.Usuarios.Tipos;

public class FuncionarioCentroEquipamiento : TipoUsuario
{
    private static readonly HashSet<Permiso> PermisosFuncionario =
    [
        Permiso.GestionarUnidadesFisicas,
        Permiso.ConsultarCatalogo,
        Permiso.RealizarPrestamo,
        Permiso.RegistrarDevolucion,
        Permiso.ConsultarInventario
    ];

    protected override IReadOnlySet<Permiso> Permisos => PermisosFuncionario;

    public override int MaxUnidadesPorPrestamo => 0;

    public override int MaxPrestamosConcurrentes => 0;
}
