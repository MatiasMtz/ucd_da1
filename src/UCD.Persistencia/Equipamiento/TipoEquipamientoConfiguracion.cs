using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UCD.Dominio.Equipamiento;

namespace UCD.Persistencia.Equipamiento;

public class TipoEquipamientoConfiguracion : IEntityTypeConfiguration<TipoEquipamiento>
{
    public void Configure(EntityTypeBuilder<TipoEquipamiento> builder)
    {
        builder.HasKey(tipo => tipo.Id);
        builder.Property(tipo => tipo.Nombre).HasMaxLength(TipoEquipamiento.LargoMaximoNombre);
        builder.Property(tipo => tipo.Descripcion).HasMaxLength(TipoEquipamiento.LargoMaximoDescripcion);
        builder.HasMany(tipo => tipo.UnidadesFisicas)
            .WithOne()
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
    }
}
