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
        builder.HasMany(prestamo => prestamo.UnidadesAsignadas)
            .WithMany()
            .UsingEntity("PrestamoUnidadFisica");
    }
}
