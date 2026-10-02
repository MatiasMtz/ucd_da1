namespace UCD.Dominio.Excepciones;

public class UsuarioNoAutorizadoExcepcion : DominioExcepcion
{
    public UsuarioNoAutorizadoExcepcion(string mensaje) : base(mensaje)
    {
    }
}
