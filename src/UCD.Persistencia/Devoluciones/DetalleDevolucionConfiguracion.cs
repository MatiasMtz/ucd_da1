using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UCD.Dominio.Devoluciones;

namespace UCD.Persistencia.Devoluciones;

public class DetalleDevolucionConfiguracion : IEntityTypeConfiguration<DetalleDevolucion>
{
    private const string ColumnaId = "Id";
    private const string ColumnaDetalleId = "DetalleDevolucionId";

    public void Configure(EntityTypeBuilder<DetalleDevolucion> builder)
    {
        builder.Property<int>(ColumnaId);
        builder.HasKey(ColumnaId);
        builder.HasOne(detalle => detalle.Unidad)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(detalle => detalle.Condicion)
            .WithOne()
            .HasForeignKey<CondicionDevolucion>(ColumnaDetalleId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Property(detalle => detalle.Observaciones)
            .HasMaxLength(DetalleDevolucion.LargoMaximoObservaciones);
    }
}
