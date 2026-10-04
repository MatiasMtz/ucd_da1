namespace UCD.Servicios.Excepciones;

public abstract class ServicioExcepcion : Exception
{
    protected ServicioExcepcion(string mensaje) : base(mensaje)
    {
    }
}
