using UCD.Dominio.Excepciones;
using UCD.Dominio.Usuarios.Tipos;

namespace UCD.Dominio.Usuarios;

public class Usuario
{
    private const int LargoMinimoContraseña = 8;
    private const int ModuloDigitoVerificador = 10;
    private const int LargoMinimoDni = 7;
    private const int LargoMaximoDni = 8;
    private const int LargoMinimoNombre = 2;
    private const int LargoMaximoNombre = 50;
    private const int LargoMinimoApellido = 2;
    private const int LargoMaximoApellido = 50;
    private const char Arroba = '@';
    private const char Punto = '.';

    public int Id { get; private set; }
    public string Dni { get; private set; }
    public string Nombre { get; private set; }
    public string Apellido { get; private set; }
    public string Email { get; private set; }
    public bool Activo { get; private set; }
    public TipoUsuario Tipo { get; private set; }
    public bool DebeCambiarContraseña { get; private set; }
    private string Contraseña { get; set; }
    private int[] CoeficientesDigitoVerificador => [2, 9, 8, 7, 6, 3, 4];

    private Usuario()
    {
        Dni = null!;
        Nombre = null!;
        Apellido = null!;
        Email = null!;
        Tipo = null!;
        Contraseña = null!;
    }

    public Usuario(string dni, string nombre, string apellido, string email, string contraseña)
    {
        Dni = dni;
        Nombre = nombre;
        Apellido = apellido;
        Email = email;
        Contraseña = contraseña;
        Activo = true;
        Tipo = new SinPermisos();
        DebeCambiarContraseña = false;
        ValidarDni();
        ValidarNombre(Nombre);
        ValidarApellido(Apellido);
        ValidarEmail(Email);
        ValidarContraseña(Contraseña);
    }

    public bool ContraseñaEsCorrecta(string contraseña)
    {
        return Contraseña == contraseña;
    }

    public void Desactivar()
    {
        Activo = false;
    }

    public void Activar()
    {
        Activo = true;
    }

    public void CambiarTipo(TipoUsuario tipo)
    {
        if (tipo is null)
        {
            throw new TipoUsuarioInvalidoExcepcion("El tipo de usuario es obligatorio");
        }

        Tipo = tipo;
    }

    public void ActualizarNombre(string nombre)
    {
        ValidarNombre(nombre);
        Nombre = nombre;
    }

    public void ActualizarApellido(string apellido)
    {
        ValidarApellido(apellido);
        Apellido = apellido;
    }

    public void ActualizarEmail(string email)
    {
        ValidarEmail(email);
        Email = email;
    }

    public void ExigirCambioDeContraseña()
    {
        DebeCambiarContraseña = true;
    }

    public void CambiarContraseña(string contraseñaActual, string nuevaContraseña)
    {
        ValidarContraseñaActual(contraseñaActual);
        ValidarContraseña(nuevaContraseña);
        Contraseña = nuevaContraseña;
        DebeCambiarContraseña = false;
    }

    public bool TienePermiso(Permiso permiso)
    {
        return Activo && Tipo.TienePermiso(permiso);
    }

    public bool PuedeSolicitarUnidades(int cantidad)
    {
        return cantidad <= Tipo.MaxUnidadesPorCatalogo;
    }

    public bool PuedeTenerOtroPrestamo(int prestamosVigentes)
    {
        return prestamosVigentes < Tipo.MaxPrestamosConcurrentes;
    }

    private void ValidarDni()
    {
        ValidarDniNoNulo();
        ValidarDniSoloDigitos();
        ValidarLargoMinimoDni();
        ValidarLargoMaximoDni();
        ValidarDigitoVerificadorDni();
    }

    private void ValidarDniNoNulo()
    {
        if (Dni is null)
        {
            throw new DniInvalidoExcepcion("El DNI es obligatorio");
        }
    }

    private void ValidarDniSoloDigitos()
    {
        if (!Dni.All(char.IsDigit))
        {
            throw new DniInvalidoExcepcion("El DNI solo puede contener dígitos");
        }
    }

    private void ValidarLargoMinimoDni()
    {
        if (Dni.Length < LargoMinimoDni)
        {
            throw new DniInvalidoExcepcion($"El DNI no puede tener menos de {LargoMinimoDni} dígitos");
        }
    }

    private void ValidarLargoMaximoDni()
    {
        if (Dni.Length > LargoMaximoDni)
        {
            throw new DniInvalidoExcepcion($"El DNI no puede tener más de {LargoMaximoDni} dígitos");
        }
    }

    private void ValidarDigitoVerificadorDni()
    {
        if (CalcularDigitoVerificador() != DigitoVerificadorDelDni())
        {
            throw new DniInvalidoExcepcion("El DNI no es una cédula uruguaya válida");
        }
    }

    private int CalcularDigitoVerificador()
    {
        var suma = 0;
        for (var posicion = 0; posicion < CoeficientesDigitoVerificador.Length; posicion++)
        {
            suma += DigitoEnPosicion(posicion) * CoeficientesDigitoVerificador[posicion];
        }
        return (ModuloDigitoVerificador - suma % ModuloDigitoVerificador) % ModuloDigitoVerificador;
    }

    private int DigitoVerificadorDelDni()
    {
        return DigitoEnPosicion(LargoMaximoDni - 1);
    }

    private int DigitoEnPosicion(int posicion)
    {
        return (int)char.GetNumericValue(DniCompletadoConCeros()[posicion]);
    }

    private string DniCompletadoConCeros()
    {
        return Dni.PadLeft(LargoMaximoDni, '0');
    }

    private void ValidarNombre(string nombre)
    {
        ValidarNombreNoNulo(nombre);
        ValidarLargoMinimoNombre(nombre);
        ValidarLargoMaximoNombre(nombre);
    }

    private void ValidarNombreNoNulo(string nombre)
    {
        if (nombre is null)
        {
            throw new NombreInvalidoExcepcion("El nombre es obligatorio");
        }
    }

    private void ValidarLargoMinimoNombre(string nombre)
    {
        if (nombre.Length < LargoMinimoNombre)
        {
            throw new NombreInvalidoExcepcion($"El nombre debe tener al menos {LargoMinimoNombre} caracteres");
        }
    }

    private void ValidarLargoMaximoNombre(string nombre)
    {
        if (nombre.Length > LargoMaximoNombre)
        {
            throw new NombreInvalidoExcepcion($"El nombre no puede tener más de {LargoMaximoNombre} caracteres");
        }
    }

    private void ValidarApellido(string apellido)
    {
        ValidarApellidoNoNulo(apellido);
        ValidarLargoMinimoApellido(apellido);
        ValidarLargoMaximoApellido(apellido);
    }

    private void ValidarApellidoNoNulo(string apellido)
    {
        if (apellido is null)
        {
            throw new ApellidoInvalidoExcepcion("El apellido es obligatorio");
        }
    }

    private void ValidarLargoMinimoApellido(string apellido)
    {
        if (apellido.Length < LargoMinimoApellido)
        {
            throw new ApellidoInvalidoExcepcion($"El apellido debe tener al menos {LargoMinimoApellido} caracteres");
        }
    }

    private void ValidarLargoMaximoApellido(string apellido)
    {
        if (apellido.Length > LargoMaximoApellido)
        {
            throw new ApellidoInvalidoExcepcion($"El apellido no puede tener más de {LargoMaximoApellido} caracteres");
        }
    }

    private void ValidarEmail(string email)
    {
        ValidarEmailNoNulo(email);
        ValidarUnicoArrobaEnEmail(email);
        ValidarTextoAntesDelArrobaEnEmail(email);
        ValidarPuntoDespuesDelArrobaEnEmail(email);
    }

    private void ValidarEmailNoNulo(string email)
    {
        if (email is null)
        {
            throw new EmailInvalidoExcepcion("El correo es obligatorio");
        }
    }

    private void ValidarUnicoArrobaEnEmail(string email)
    {
        if (email.Count(caracter => caracter == Arroba) != 1)
        {
            throw new EmailInvalidoExcepcion("El correo debe contener exactamente un @");
        }
    }

    private void ValidarTextoAntesDelArrobaEnEmail(string email)
    {
        if (email.StartsWith(Arroba))
        {
            throw new EmailInvalidoExcepcion("El correo debe tener texto antes del @");
        }
    }

    private void ValidarPuntoDespuesDelArrobaEnEmail(string email)
    {
        if (!DominioDelEmail(email).Contains(Punto))
        {
            throw new EmailInvalidoExcepcion("El correo debe tener un punto después del @");
        }
    }

    private string DominioDelEmail(string email)
    {
        return email.Substring(email.IndexOf(Arroba) + 1);
    }

    private void ValidarContraseñaActual(string contraseñaActual)
    {
        if (!ContraseñaEsCorrecta(contraseñaActual))
        {
            throw new ContraseñaIncorrectaExcepcion("La contraseña actual no es correcta");
        }
    }

    private void ValidarContraseña(string contraseña)
    {
        ValidarContraseñaNoNula(contraseña);
        ValidarLargoMinimoContraseña(contraseña);
        ValidarMayusculaEnContraseña(contraseña);
        ValidarMinusculaEnContraseña(contraseña);
        ValidarDigitoEnContraseña(contraseña);
    }

    private void ValidarContraseñaNoNula(string contraseña)
    {
        if (contraseña is null)
        {
            throw new ContraseñaInvalidaExcepcion("La contraseña es obligatoria");
        }
    }

    private void ValidarLargoMinimoContraseña(string contraseña)
    {
        if (contraseña.Length < LargoMinimoContraseña)
        {
            throw new ContraseñaInvalidaExcepcion($"La contraseña debe tener al menos {LargoMinimoContraseña} caracteres");
        }
    }

    private void ValidarMayusculaEnContraseña(string contraseña)
    {
        if (!contraseña.Any(char.IsUpper))
        {
            throw new ContraseñaInvalidaExcepcion("La contraseña debe tener al menos una mayúscula");
        }
    }

    private void ValidarMinusculaEnContraseña(string contraseña)
    {
        if (!contraseña.Any(char.IsLower))
        {
            throw new ContraseñaInvalidaExcepcion("La contraseña debe tener al menos una minúscula");
        }
    }

    private void ValidarDigitoEnContraseña(string contraseña)
    {
        if (!contraseña.Any(char.IsDigit))
        {
            throw new ContraseñaInvalidaExcepcion("La contraseña debe tener al menos un dígito");
        }
    }
}
