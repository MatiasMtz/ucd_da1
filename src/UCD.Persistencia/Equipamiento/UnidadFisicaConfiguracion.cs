using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UCD.Dominio.Equipamiento;

namespace UCD.Persistencia.Equipamiento;

public class UnidadFisicaConfiguracion : IEntityTypeConfiguration<UnidadFisica>
{
    public void Configure(EntityTypeBuilder<UnidadFisica> builder)
    {
        builder.HasKey(unidad => unidad.Id);
        builder.Property(unidad => unidad.Identificacion).HasMaxLength(UnidadFisica.LargoIdentificacion);
        builder.Property(unidad => unidad.Ubicacion).HasMaxLength(UnidadFisica.LargoMaximoUbicacion);
        builder.Property(unidad => unidad.NumeroSerie).HasMaxLength(UnidadFisica.LargoMaximoNumeroSerie);
        builder.Property(unidad => unidad.Observaciones).HasMaxLength(UnidadFisica.LargoMaximoObservaciones);
        builder.HasIndex(unidad => unidad.Identificacion).IsUnique();
        builder.HasIndex(unidad => unidad.NumeroSerie).IsUnique();
    }
}
