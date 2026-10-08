namespace UCD.Servicios.Tiempo;

public interface IReloj
{
    DateTime Hoy { get; }

    DateTime Ahora { get; }
}
