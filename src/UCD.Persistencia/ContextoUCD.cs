using Microsoft.EntityFrameworkCore;
using UCD.Dominio.Usuarios.Tipos;

namespace UCD.Persistencia;

public class ContextoUCD : DbContext
{
    public DbSet<TipoUsuario> TiposUsuario { get; set; }

    public ContextoUCD(DbContextOptions<ContextoUCD> opciones) : base(opciones)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ContextoUCD).Assembly);
    }
}