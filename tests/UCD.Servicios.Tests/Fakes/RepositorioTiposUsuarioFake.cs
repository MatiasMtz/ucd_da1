using UCD.Dominio.Usuarios.Tipos;

namespace UCD.Servicios.Tests.Fakes;

internal class RepositorioTiposUsuarioFake : IRepositorioTiposUsuario
{
    private readonly List<TipoUsuario> tipos =
    [
        new Administrador(),
        new Supervisor(),
        new FuncionarioCentroEquipamiento(),
        new Docente(),
        new Estudiante(),
        new SinPermisos()
    ];

    public List<TipoUsuario> Actualizados { get; } = [];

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
}
