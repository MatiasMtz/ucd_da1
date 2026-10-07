using UCD.Dominio.Usuarios;
using UCD.Dominio.Usuarios.Tipos;
using UCD.Persistencia.Usuarios;

namespace UCD.Web.Datos;

public class UsuariosIniciales
{
    private const string ApellidoDemo = "Demo";
    private const string ContraseñaInicial = "Inicial1234";

    public IRepositorioUsuarios CrearRepositorio()
    {
        var repositorio = new RepositorioUsuariosEnMemoria();
        repositorio.Agregar(CrearRoot());
        repositorio.Agregar(CrearDemo("45678905", "Docente", "docente@ucd.edu.uy", new Docente()));
        repositorio.Agregar(CrearDemo("30000004", "Estudiante", "estudiante@ucd.edu.uy", new Estudiante()));
        repositorio.Agregar(CrearDemo("12345672", "Funcionario", "funcionario@ucd.edu.uy", new FuncionarioCentroEquipamiento()));
        repositorio.Agregar(CrearDemo("40000002", "Supervisor", "supervisor@ucd.edu.uy", new Supervisor()));
        return repositorio;
    }

    private Usuario CrearRoot()
    {
        var root = new Usuario("11111111", "Root", "Sistema", "root@ucd.edu.uy", "Root1234");
        root.CambiarTipo(new Administrador());
        return root;
    }

    private Usuario CrearDemo(string dni, string nombre, string email, TipoUsuario tipo)
    {
        var usuario = new Usuario(dni, nombre, ApellidoDemo, email, ContraseñaInicial);
        usuario.CambiarTipo(tipo);
        usuario.ExigirCambioDeContraseña();
        return usuario;
    }
}
