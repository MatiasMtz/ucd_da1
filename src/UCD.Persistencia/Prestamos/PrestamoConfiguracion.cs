using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UCD.Dominio.Prestamos;

namespace UCD.Persistencia.Prestamos;

public class PrestamoConfiguracion : IEntityTypeConfiguration<Prestamo>
{
    public void Configure(EntityTypeBuilder<Prestamo> builder)
    {
        builder.HasKey(prestamo => prestamo.Id);
        builder.Ignore(prestamo => prestamo.Catalogo);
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
            .UsingEntity("PrestamoUnidadFisica");
    }
}
