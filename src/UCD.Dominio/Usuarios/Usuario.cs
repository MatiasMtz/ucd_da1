using UCD.Dominio.Excepciones;

namespace UCD.Dominio.Usuarios;

public class Usuario
{
    private const int LargoMinimoContraseña = 8;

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
        ValidarContraseña();
    }

    public bool ContraseñaEsCorrecta(string contraseña)
    {
        return Contraseña == contraseña;
    }

    private void ValidarContraseña()
    {
        ValidarLargoMinimoContraseña();
        ValidarMayusculaEnContraseña();
        ValidarMinusculaEnContraseña();
        ValidarDigitoEnContraseña();
    }

    private void ValidarLargoMinimoContraseña()
    {
        if (Contraseña.Length < LargoMinimoContraseña)
        {
            throw new ContraseñaInvalidaExcepcion($"La contraseña debe tener al menos {LargoMinimoContraseña} caracteres");
        }
    }

    private void ValidarMayusculaEnContraseña()
    {
        if (!Contraseña.Any(char.IsUpper))
        {
            throw new ContraseñaInvalidaExcepcion("La contraseña debe tener al menos una mayúscula");
        }
    }

    private void ValidarMinusculaEnContraseña()
    {
        if (!Contraseña.Any(char.IsLower))
        {
            throw new ContraseñaInvalidaExcepcion("La contraseña debe tener al menos una minúscula");
        }
    }

    private void ValidarDigitoEnContraseña()
    {
        if (!Contraseña.Any(char.IsDigit))
        {
            throw new ContraseñaInvalidaExcepcion("La contraseña debe tener al menos un dígito");
        }
    }
}
