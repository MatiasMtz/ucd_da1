namespace UCD.Servicios.Tiempo;

public class RelojSistema : IReloj
{
    public DateTime Hoy => DateTime.Today;

    public DateTime Ahora => DateTime.MinValue;
}
