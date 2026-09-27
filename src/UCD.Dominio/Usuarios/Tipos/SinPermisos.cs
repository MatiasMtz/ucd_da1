namespace UCD.Dominio.Usuarios.Tipos;

public class SinPermisos
{
    public bool TienePermiso(Permiso permiso)
    {
        return false;
    }
}
