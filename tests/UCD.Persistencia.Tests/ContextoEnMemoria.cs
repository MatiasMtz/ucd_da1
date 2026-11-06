using Microsoft.EntityFrameworkCore;

namespace UCD.Persistencia.Tests;

public static class ContextoEnMemoria
{
    public static ContextoUCD Crear()
    {
        var opciones = new DbContextOptionsBuilder<ContextoUCD>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new ContextoUCD(opciones);
    }
}