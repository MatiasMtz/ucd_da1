namespace UCD.Dominio.Usuarios.Tipos;

public class Docente : TipoUsuario
{
    private static readonly HashSet<Permiso> PermisosDocente =
    [
        Permiso.SolicitarPrestamo,
        Permiso.ConsultarCatalogo
    ];

    protected override IReadOnlySet<Permiso> Permisos => PermisosDocente;

    public int MaxUnidadesPorPrestamo => 40;
}
