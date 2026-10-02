using UCD.Dominio.Equipamiento;

namespace UCD.Servicios.Equipamiento;

public class ServicioConsultaCatalogo
{
    private readonly IRepositorioCatalogo repositorio;

    public ServicioConsultaCatalogo(IRepositorioCatalogo repositorio)
    {
        ArgumentNullException.ThrowIfNull(repositorio);
        this.repositorio = repositorio;
    }

    public IReadOnlyList<TipoEquipamiento> ConsultarPorCategoria(Categoria categoria)
    {
        Catalogo catalogo = repositorio.Obtener();
        return catalogo.TiposEquipamiento
            .Where(tipoEquipamiento => tipoEquipamiento.Categoria == categoria)
            .ToList();
    }

    public IReadOnlyList<TipoEquipamiento> ConsultarPorEstado(EstadoTipoEquipamiento estado)
    {
        Catalogo catalogo = repositorio.Obtener();
        return catalogo.TiposEquipamiento
            .Where(tipoEquipamiento => tipoEquipamiento.Estado == estado)
            .ToList();
    }
}
