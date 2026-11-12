using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UCD.Dominio.Equipamiento;
using UCD.Dominio.Prestamos;

namespace UCD.Persistencia.Prestamos;

public class PrestamoConfiguracion : IEntityTypeConfiguration<Prestamo>
{
    public const string TablaUnidadesAsignadas = "PrestamoUnidadFisica";

    private const int LargoMaximoEstado = 20;

    public void Configure(EntityTypeBuilder<Prestamo> builder)
    {
        builder.HasKey(prestamo => prestamo.Id);
        builder.Ignore(prestamo => prestamo.Catalogo);
        builder.Property(prestamo => prestamo.Estado)
            .HasConversion<string>()
            .HasMaxLength(LargoMaximoEstado);
        builder.HasOne(prestamo => prestamo.Solicitante)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(prestamo => prestamo.Resolutor)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(prestamo => prestamo.TipoEquipamiento)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(prestamo => prestamo.UnidadesAsignadas)
            .WithMany()
            .UsingEntity(
                TablaUnidadesAsignadas,
                unidad => unidad.HasOne(typeof(UnidadFisica)).WithMany().OnDelete(DeleteBehavior.Restrict),
                prestamo => prestamo.HasOne(typeof(Prestamo)).WithMany().OnDelete(DeleteBehavior.Restrict));
    }
}
