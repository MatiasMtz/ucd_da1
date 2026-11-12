using UCD.Dominio.Usuarios;
using UCD.Dominio.Usuarios.Tipos;
using UCD.Servicios.Excepciones;

namespace UCD.Servicios.Usuarios;

public class ServicioUsuarioRoot : IServicioUsuarioRoot
{
    private const string DniRoot = "11111111";
    private const string NombreRoot = "Root";
    private const string ApellidoRoot = "Sistema";
    private const string EmailRoot = "root@ucd.edu.uy";
    private const string ContrasenaRoot = "Root1234";
    private const string DescripcionAdministrador =
        "Acceso completo al sistema: usuarios, tipos de usuario, catálogos y préstamos.";

    private readonly IRepositorioUsuarios repositorioUsuarios;
    private readonly IRepositorioTiposUsuario repositorioTipos;

    public ServicioUsuarioRoot(IRepositorioUsuarios repositorioUsuarios, IRepositorioTiposUsuario repositorioTipos)
    {
        ValidarRepositorioUsuariosNoNulo(repositorioUsuarios);
        ValidarRepositorioTiposNoNulo(repositorioTipos);

        this.repositorioUsuarios = repositorioUsuarios;
        this.repositorioTipos = repositorioTipos;
    }

    public void CrearSiFalta()
    {
        if (ExisteRoot())
        {
            return;
        }

        repositorioUsuarios.Agregar(CrearRoot());
    }

    private void ValidarRepositorioUsuariosNoNulo(IRepositorioUsuarios repositorioUsuarios)
    {
        if (repositorioUsuarios is null)
        {
            throw new RepositorioNuloExcepcion("El repositorio de usuarios es obligatorio");
        }
    }

    private void ValidarRepositorioTiposNoNulo(IRepositorioTiposUsuario repositorioTipos)
    {
        if (repositorioTipos is null)
        {
            throw new RepositorioNuloExcepcion("El repositorio de tipos de usuario es obligatorio");
        }
    }

    private bool ExisteRoot()
    {
        return repositorioUsuarios.ExisteEmail(EmailRoot);
    }

    private Usuario CrearRoot()
    {
        var root = new Usuario(DniRoot, NombreRoot, ApellidoRoot, EmailRoot, ContrasenaRoot);
        root.CambiarTipo(ObtenerAdministrador());
        return root;
    }

    private Administrador ObtenerAdministrador()
    {
        return repositorioTipos.ObtenerTodos().OfType<Administrador>().FirstOrDefault() ?? CrearAdministrador();
    }

    private Administrador CrearAdministrador()
    {
        var administrador = new Administrador();
        administrador.ActualizarDescripcion(DescripcionAdministrador);
        return administrador;
    }
}
