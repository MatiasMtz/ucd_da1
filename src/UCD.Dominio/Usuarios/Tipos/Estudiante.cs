namespace UCD.Dominio.Usuarios.Tipos;

public class Estudiante : TipoUsuario
{
    private static readonly HashSet<Permiso> Permisos =
    [
        Permiso.SolicitarPrestamo
    ];

    public override bool TienePermiso(Permiso permiso)
    {
        return Permisos.Contains(permiso);
    }
}
