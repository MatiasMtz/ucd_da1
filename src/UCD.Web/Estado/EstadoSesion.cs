using UCD.Dominio.Equipamiento;
using UCD.Dominio.Usuarios;
using UCD.Dominio.Usuarios.Tipos;

namespace UCD.Web.Estado;

public class EstadoSesion
{
    public Usuario? UsuarioActual { get; private set; }

    public Catalogo? CatalogoElegido { get; private set; }

    public bool HaySesionIniciada => UsuarioActual is not null;

    public bool HayCatalogoElegido => CatalogoElegido is not null;

    public event Action? Cambio;

    public void Iniciar(Usuario usuario)
    {
        UsuarioActual = usuario;
        Cambio?.Invoke();
    }

    public void Cerrar()
    {
        UsuarioActual = null;
        CatalogoElegido = null;
        Cambio?.Invoke();
    }

    public void ElegirCatalogo(Catalogo catalogo)
    {
        CatalogoElegido = catalogo;
        Cambio?.Invoke();
    }

    public void OlvidarCatalogo()
    {
        CatalogoElegido = null;
        Cambio?.Invoke();
    }

    public void NotificarCambio()
    {
        Cambio?.Invoke();
    }

    public bool Puede(Permiso permiso)
    {
        return UsuarioActual is not null && UsuarioActual.TienePermiso(permiso);
    }
}
