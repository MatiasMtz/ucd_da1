using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UCD.Dominio.Usuarios;

namespace UCD.Persistencia.Usuarios;

public class UsuarioConfiguracion : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.HasKey(usuario => usuario.Id);

        builder.HasIndex(usuario => usuario.Dni).IsUnique();
        builder.HasIndex(usuario => usuario.Email).IsUnique();

        builder.Property<string>("Contraseña").IsRequired();

        builder.HasOne(usuario => usuario.Tipo)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);
    }
}
