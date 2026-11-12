using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UCD.Dominio.Historial;

namespace UCD.Persistencia.Historial;

public class MovimientoConfiguracion : IEntityTypeConfiguration<Movimiento>
{
    public void Configure(EntityTypeBuilder<Movimiento> builder)
    {
        builder.HasKey(movimiento => movimiento.Id);
        builder.Ignore(movimiento => movimiento.Solicitante);
        builder.Ignore(movimiento => movimiento.Catalogo);
        builder.HasDiscriminator(movimiento => movimiento.Tipo)
            .HasValue<MovimientoSolicitud>(TipoMovimiento.Solicitud)
            .HasValue<MovimientoAprobacion>(TipoMovimiento.Aprobacion)
            .HasValue<MovimientoRechazo>(TipoMovimiento.Rechazo)
            .HasValue<MovimientoPrestamo>(TipoMovimiento.Prestamo)
            .HasValue<MovimientoDevolucion>(TipoMovimiento.Devolucion);
    }
}
