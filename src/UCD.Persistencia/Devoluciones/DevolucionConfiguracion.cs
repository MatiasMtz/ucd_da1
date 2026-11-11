using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UCD.Dominio.Devoluciones;

namespace UCD.Persistencia.Devoluciones;

public class DevolucionConfiguracion : IEntityTypeConfiguration<Devolucion>
{
    private const string ColumnaId = "Id";

    public void Configure(EntityTypeBuilder<Devolucion> builder)
    {
        builder.Property<int>(ColumnaId);
        builder.HasKey(ColumnaId);
    }
}
