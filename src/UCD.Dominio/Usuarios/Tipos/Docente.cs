namespace UCD.Dominio.Usuarios.Tipos;

public class Docente : TipoUsuario
{
    private static readonly HashSet<Permiso> Permisos =
    [
        Permiso.SolicitarPrestamo,
        Permiso.ConsultarCatalogo
    ];

    public override bool TienePermiso(Permiso permiso)
    {
        return Permisos.Contains(permiso);
    }
}
