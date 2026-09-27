namespace UCD.Dominio.Usuarios.Tipos;

public abstract class TipoUsuario
{
    public abstract bool TienePermiso(Permiso permiso);
}
