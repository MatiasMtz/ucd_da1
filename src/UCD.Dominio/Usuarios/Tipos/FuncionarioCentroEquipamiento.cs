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

    public override string Nombre => "Funcionario del centro";

    protected override IReadOnlySet<Permiso> Permisos => PermisosFuncionario;

    public FuncionarioCentroEquipamiento() : base(SinPrestamos, SinPrestamos)
    {
    }
}
