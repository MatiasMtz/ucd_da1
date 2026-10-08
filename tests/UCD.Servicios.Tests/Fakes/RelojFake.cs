using UCD.Servicios.Tiempo;

namespace UCD.Servicios.Tests.Fakes;

public class RelojFake : IReloj
{
    public DateTime Hoy => Ahora.Date;

    public DateTime Ahora { get; }

    public RelojFake(DateTime ahora)
    {
        Ahora = ahora;
    }
}
