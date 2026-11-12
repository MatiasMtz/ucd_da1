using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UCD.Dominio.Historial;

namespace UCD.Persistencia.Historial;

public class MovimientoConfiguracion : IEntityTypeConfiguration<Movimiento>
{
    private const int LargoMaximoTipo = 20;

    public void Configure(EntityTypeBuilder<Movimiento> builder)
    {
        builder.HasKey(movimiento => movimiento.Id);
        builder.Ignore(movimiento => movimiento.Solicitante);
        builder.Ignore(movimiento => movimiento.Catalogo);
        builder.Property(movimiento => movimiento.FechaHora);
        builder.Property(movimiento => movimiento.Tipo)
            .HasConversion<string>()
            .HasMaxLength(LargoMaximoTipo);
        builder.HasDiscriminator(movimiento => movimiento.Tipo)
            .HasValue<MovimientoSolicitud>(TipoMovimiento.Solicitud)
            .HasValue<MovimientoAprobacion>(TipoMovimiento.Aprobacion)
            .HasValue<MovimientoRechazo>(TipoMovimiento.Rechazo)
            .HasValue<MovimientoPrestamo>(TipoMovimiento.Prestamo)
            .HasValue<MovimientoDevolucion>(TipoMovimiento.Devolucion);
        builder.HasOne(movimiento => movimiento.Prestamo)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(movimiento => movimiento.Resolutor)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);
    }
}
