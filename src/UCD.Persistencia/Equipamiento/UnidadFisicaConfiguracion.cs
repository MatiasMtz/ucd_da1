using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UCD.Dominio.Equipamiento;

namespace UCD.Persistencia.Equipamiento;

public class UnidadFisicaConfiguracion : IEntityTypeConfiguration<UnidadFisica>
{
    public void Configure(EntityTypeBuilder<UnidadFisica> builder)
    {
        builder.HasKey(unidad => unidad.Id);
        builder.HasIndex(unidad => unidad.Identificacion).IsUnique();
        builder.HasIndex(unidad => unidad.NumeroSerie).IsUnique();
    }
}
