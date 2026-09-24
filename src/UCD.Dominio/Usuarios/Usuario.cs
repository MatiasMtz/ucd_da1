namespace UCD.Dominio.Usuarios;

public class Usuario
{
    public string Dni { get; private set; }
    public string Nombre { get; private set; }
    public string Apellido { get; private set; }
    public string Email { get; private set; }
    private string Contraseña { get; set; }

    public Usuario(string dni, string nombre, string apellido, string email, string contraseña)
    {
        Dni = dni;
        Nombre = nombre;
        Apellido = apellido;
        Email = email;
        Contraseña = contraseña;
    }

    public bool ContraseñaEsCorrecta(string contraseña)
    {
        return Contraseña == contraseña;
    }
}
