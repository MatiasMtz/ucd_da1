using UCD.Dominio.Equipamiento;
using UCD.Dominio.Usuarios;

namespace UCD.Servicios.Equipamiento;

public interface IServicioConsultaInventario
{
    InventarioDeEquipamiento ConsultarPorTipo(Usuario usuario, TipoEquipamiento tipoEquipamiento);

    IReadOnlyList<InventarioDeEquipamiento> ConsultarPorCategoria(Usuario usuario, Categoria categoria);

    IReadOnlyList<InventarioDeEquipamiento> ConsultarPorCategoria(Usuario usuario, Catalogo catalogo,
        Categoria categoria);
}
