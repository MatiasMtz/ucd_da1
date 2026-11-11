using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UCD.Dominio.Devoluciones;

namespace UCD.Persistencia.Devoluciones;

public class CondicionDevolucionConfiguracion : IEntityTypeConfiguration<CondicionDevolucion>
{
    private const string ColumnaId = "Id";
    private const string ColumnaDiscriminador = "Tipo";

    public void Configure(EntityTypeBuilder<CondicionDevolucion> builder)
    {
        builder.Property<int>(ColumnaId);
        builder.HasKey(ColumnaId);
        builder.HasDiscriminator<string>(ColumnaDiscriminador)
            .HasValue<CondicionSinObservaciones>(nameof(CondicionSinObservaciones))
            .HasValue<CondicionConFallas>(nameof(CondicionConFallas))
            .HasValue<CondicionDañada>(nameof(CondicionDañada));
    }
}
