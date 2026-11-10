using UCD.Dominio.Equipamiento;
using UCD.Dominio.Usuarios;

namespace UCD.Servicios.Equipamiento;

public interface IServicioConsultaCatalogo
{
    IReadOnlyList<TipoEquipamiento> Consultar(Usuario usuario, FiltroCatalogo filtro);

    IReadOnlyList<TipoEquipamiento> Consultar(Usuario usuario, Catalogo catalogo, FiltroCatalogo filtro);

    IReadOnlyList<UnidadFisica> ConsultarUnidadesDisponibles(Usuario usuario,
        TipoEquipamiento tipoEquipamiento);
}
