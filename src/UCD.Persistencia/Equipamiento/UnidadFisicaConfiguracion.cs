using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UCD.Dominio.Equipamiento;

namespace UCD.Persistencia.Equipamiento;

public class UnidadFisicaConfiguracion : IEntityTypeConfiguration<UnidadFisica>
{
    public void Configure(EntityTypeBuilder<UnidadFisica> builder)
    {
        builder.HasKey(unidad => unidad.Id);
        builder.Property(unidad => unidad.Identificacion).HasMaxLength(8);
        builder.Property(unidad => unidad.Ubicacion).HasMaxLength(80);
        builder.Property(unidad => unidad.NumeroSerie).HasMaxLength(50);
        builder.Property(unidad => unidad.Observaciones).HasMaxLength(300);
        builder.HasIndex(unidad => unidad.Identificacion).IsUnique();
        builder.HasIndex(unidad => unidad.NumeroSerie).IsUnique();
    }
}
