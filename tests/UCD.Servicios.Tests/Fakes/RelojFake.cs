using UCD.Servicios.Tiempo;

namespace UCD.Servicios.Tests.Fakes;

public class RelojFake : IReloj
{
    public DateTime Hoy { get; }

    public RelojFake(DateTime hoy)
    {
        Hoy = hoy.Date;
    }
}
