using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UCD.Dominio.Auditoria;

namespace UCD.Persistencia.Auditoria;

public class RegistroAuditoriaConfiguracion : IEntityTypeConfiguration<RegistroAuditoria>
{
    public void Configure(EntityTypeBuilder<RegistroAuditoria> builder)
    {
        builder.HasKey(registro => registro.Id);
        builder.HasOne(registro => registro.Ejecutor)
            .WithMany()
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
