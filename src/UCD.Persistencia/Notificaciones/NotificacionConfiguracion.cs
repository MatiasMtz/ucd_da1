using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UCD.Dominio.Notificaciones;

namespace UCD.Persistencia.Notificaciones;

public class NotificacionConfiguracion : IEntityTypeConfiguration<Notificacion>
{
    private const string ColumnaDiscriminador = "Tipo";

    public void Configure(EntityTypeBuilder<Notificacion> builder)
    {
        builder.HasKey(notificacion => notificacion.Id);
        builder.HasOne(notificacion => notificacion.Prestamo)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasDiscriminator<string>(ColumnaDiscriminador)
            .HasValue<NotificacionAprobacion>(nameof(NotificacionAprobacion))
            .HasValue<NotificacionRechazo>(nameof(NotificacionRechazo))
            .HasValue<NotificacionVencimiento>(nameof(NotificacionVencimiento));
    }
}
