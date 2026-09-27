namespace UCD.Dominio.Usuarios.Tipos;

public class SinPermisos : TipoUsuario
{
    public override bool TienePermiso(Permiso permiso)
    {
        return false;
    }
}
