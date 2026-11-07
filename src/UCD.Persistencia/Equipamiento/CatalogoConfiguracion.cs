using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UCD.Dominio.Equipamiento;

namespace UCD.Persistencia.Equipamiento;

public class CatalogoConfiguracion : IEntityTypeConfiguration<Catalogo>
{
    public void Configure(EntityTypeBuilder<Catalogo> builder)
    {
        builder.HasKey(catalogo => catalogo.Id);
        builder.Property(catalogo => catalogo.Nombre).HasMaxLength(Catalogo.LargoMaximoNombre);
    }
}
