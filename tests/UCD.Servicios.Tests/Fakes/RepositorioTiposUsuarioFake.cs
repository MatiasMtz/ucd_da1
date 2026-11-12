using UCD.Dominio.Usuarios.Tipos;

namespace UCD.Servicios.Tests.Fakes;

internal class RepositorioTiposUsuarioFake : IRepositorioTiposUsuario
{
    private readonly List<TipoUsuario> tipos;

    public List<TipoUsuario> Actualizados { get; } = [];

    public RepositorioTiposUsuarioFake()
        : this(new Administrador(), new Supervisor(), new FuncionarioCentroEquipamiento(),
            new Docente(), new Estudiante(), new SinPermisos())
    {
    }

    public RepositorioTiposUsuarioFake(params TipoUsuario[] tipos)
    {
        this.tipos = [.. tipos];
    }

    public IReadOnlyList<TipoUsuario> ObtenerTodos()
    {
        return tipos;
    }

    public void Actualizar(TipoUsuario tipo)
    {
        Actualizados.Add(tipo);
    }

    public TipoUsuario ObtenerSinPermisos()
    {
        return tipos.OfType<SinPermisos>().First();
    }

    public Administrador? ObtenerAdministrador()
    {
        return tipos.OfType<Administrador>().FirstOrDefault();
    }
}
