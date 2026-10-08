namespace UCD.Servicios.Excepciones;

public class UsuarioNoAutorizadoExcepcion : ServicioExcepcion
{
    public UsuarioNoAutorizadoExcepcion(string mensaje) : base(mensaje)
    {
    }
}
