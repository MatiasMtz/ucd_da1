using Microsoft.EntityFrameworkCore;
using UCD.Dominio.Auditoria;
using UCD.Dominio.Devoluciones;
using UCD.Dominio.Notificaciones;
using UCD.Dominio.Prestamos;
using UCD.Dominio.Equipamiento;
using UCD.Dominio.Historial;
using UCD.Dominio.Usuarios;
using UCD.Dominio.Usuarios.Tipos;

namespace UCD.Persistencia;

public class ContextoUCD : DbContext
{
    public DbSet<TipoUsuario> TiposUsuario { get; set; }

    public DbSet<Usuario> Usuarios { get; set; }

    public DbSet<Prestamo> Prestamos { get; set; }

    public DbSet<Devolucion> Devoluciones { get; set; }

    public DbSet<Notificacion> Notificaciones { get; set; }

    public DbSet<RegistroAuditoria> RegistrosAuditoria { get; set; }

    public DbSet<Catalogo> Catalogos { get; set; }

    public DbSet<Movimiento> Movimientos { get; set; }


    public ContextoUCD(DbContextOptions<ContextoUCD> opciones) : base(opciones)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ContextoUCD).Assembly);
    }
}
