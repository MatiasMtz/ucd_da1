using UCD.Dominio.Usuarios;
using UCD.Dominio.Usuarios.Tipos;
using UCD.Persistencia.Usuarios;

namespace UCD.Web.Datos;

public class UsuariosIniciales
{
    private const string ApellidoDemo = "Demo";
    private const string ContrasenaInicial = "Inicial1234";

    public IRepositorioUsuarios CrearRepositorio(IRepositorioTiposUsuario tipos)
    {
        var repositorio = new RepositorioUsuariosEnMemoria();
        repositorio.Agregar(CrearRoot(TipoDe<Administrador>(tipos)));
        repositorio.Agregar(CrearDemo("45678905", "Docente", "docente@ucd.edu.uy", TipoDe<Docente>(tipos)));
        repositorio.Agregar(CrearDemo("30000004", "Estudiante", "estudiante@ucd.edu.uy", TipoDe<Estudiante>(tipos)));
        repositorio.Agregar(CrearDemo("12345672", "Funcionario", "funcionario@ucd.edu.uy",
            TipoDe<FuncionarioCentroEquipamiento>(tipos)));
        repositorio.Agregar(CrearDemo("40000002", "Supervisor", "supervisor@ucd.edu.uy", TipoDe<Supervisor>(tipos)));
        return repositorio;
    }

    private TipoUsuario TipoDe<T>(IRepositorioTiposUsuario tipos) where T : TipoUsuario
    {
        return tipos.ObtenerTodos().OfType<T>().Single();
    }

    private Usuario CrearRoot(TipoUsuario administrador)
    {
        var root = new Usuario("11111111", "Root", "Sistema", "root@ucd.edu.uy", "Root1234");
        root.CambiarTipo(administrador);
        return root;
    }

    private Usuario CrearDemo(string dni, string nombre, string email, TipoUsuario tipo)
    {
        var usuario = new Usuario(dni, nombre, ApellidoDemo, email, ContrasenaInicial);
        usuario.CambiarTipo(tipo);
        usuario.ExigirCambioDeContraseña();
        return usuario;
    }
}
