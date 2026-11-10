using UCD.Dominio.Usuarios;
using UCD.Dominio.Usuarios.Tipos;
using UCD.Persistencia.Usuarios;

namespace UCD.Web.Datos;

public class UsuariosIniciales
{
    private const string ApellidoDemo = "Demo";
    private const string ContrasenaInicial = "Inicial1234";
    private const int PosicionAdministrador = 0;
    private const int PosicionSupervisor = 1;
    private const int PosicionFuncionario = 2;
    private const int PosicionDocente = 3;
    private const int PosicionEstudiante = 4;

    public IRepositorioUsuarios CrearRepositorio(IRepositorioTiposUsuario repositorioTipos)
    {
        var tipos = repositorioTipos.ObtenerTodos();
        var repositorio = new RepositorioUsuariosEnMemoria();
        repositorio.Agregar(CrearRoot(tipos[PosicionAdministrador]));
        repositorio.Agregar(CrearDemo("45678905", "Docente", "docente@ucd.edu.uy", tipos[PosicionDocente]));
        repositorio.Agregar(CrearDemo("30000004", "Estudiante", "estudiante@ucd.edu.uy", tipos[PosicionEstudiante]));
        repositorio.Agregar(CrearDemo("12345672", "Funcionario", "funcionario@ucd.edu.uy", tipos[PosicionFuncionario]));
        repositorio.Agregar(CrearDemo("40000002", "Supervisor", "supervisor@ucd.edu.uy", tipos[PosicionSupervisor]));
        return repositorio;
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
