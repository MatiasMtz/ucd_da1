using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UCD.Dominio.Historial;

namespace UCD.Persistencia.Historial;

public class MovimientoDeUnidadConfiguracion : IEntityTypeConfiguration<MovimientoDeUnidad>
{
    public void Configure(EntityTypeBuilder<MovimientoDeUnidad> builder)
    {
        builder.HasOne(movimiento => movimiento.Unidad)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);
    }
}
