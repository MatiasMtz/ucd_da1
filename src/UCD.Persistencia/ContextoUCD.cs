using Microsoft.EntityFrameworkCore;

namespace UCD.Persistencia;

public class ContextoUCD : DbContext
{
    public ContextoUCD(DbContextOptions<ContextoUCD> opciones) : base(opciones)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ContextoUCD).Assembly);
    }
}