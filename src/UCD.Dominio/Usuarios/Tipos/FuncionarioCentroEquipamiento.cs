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

    protected override bool TopesConfigurables => false;

    public FuncionarioCentroEquipamiento() : base(SinPrestamos, SinPrestamos)
    {
    }
}
