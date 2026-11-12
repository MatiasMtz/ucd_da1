using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UCD.Dominio.Usuarios.Tipos;

namespace UCD.Persistencia.Usuarios;

public class TipoUsuarioConfiguracion : IEntityTypeConfiguration<TipoUsuario>
{
    private const string ColumnaDiscriminador = "Tipo";

    public void Configure(EntityTypeBuilder<TipoUsuario> builder)
    {
        builder.HasKey(tipo => tipo.Id);
        builder.Property(tipo => tipo.Descripcion).HasMaxLength(TipoUsuario.LargoMaximoDescripcion).IsRequired();
        builder.HasDiscriminator<string>(ColumnaDiscriminador)
            .HasValue<Administrador>(nameof(Administrador))
            .HasValue<Supervisor>(nameof(Supervisor))
            .HasValue<FuncionarioCentroEquipamiento>(nameof(FuncionarioCentroEquipamiento))
            .HasValue<Docente>(nameof(Docente))
            .HasValue<Estudiante>(nameof(Estudiante))
            .HasValue<SinPermisos>(nameof(SinPermisos));
    }
}
