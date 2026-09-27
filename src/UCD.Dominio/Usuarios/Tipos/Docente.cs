namespace UCD.Dominio.Usuarios.Tipos;

public class Docente : TipoUsuario
{
    public override bool TienePermiso(Permiso permiso)
    {
        return permiso == Permiso.SolicitarPrestamo;
    }
}
