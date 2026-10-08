namespace UCD.Servicios.Tiempo;

public class RelojSistema : IReloj
{
    public DateTime Ahora => DateTime.Now;
}
