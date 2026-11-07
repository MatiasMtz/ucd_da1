using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UCD.Dominio.Equipamiento;

namespace UCD.Persistencia.Equipamiento;

public class TipoEquipamientoConfiguracion : IEntityTypeConfiguration<TipoEquipamiento>
{
    public void Configure(EntityTypeBuilder<TipoEquipamiento> builder)
    {
        builder.HasKey(tipo => tipo.Id);
        builder.Property(tipo => tipo.Nombre).HasMaxLength(80);
        builder.Property(tipo => tipo.Descripcion).HasMaxLength(300);
    }
}
