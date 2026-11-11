using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UCD.Dominio.Devoluciones;

namespace UCD.Persistencia.Devoluciones;

public class DetalleDevolucionConfiguracion : IEntityTypeConfiguration<DetalleDevolucion>
{
    private const string ColumnaId = "Id";

    public void Configure(EntityTypeBuilder<DetalleDevolucion> builder)
    {
        builder.Property<int>(ColumnaId);
        builder.HasKey(ColumnaId);
        builder.HasOne(detalle => detalle.Unidad)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);
    }
}
