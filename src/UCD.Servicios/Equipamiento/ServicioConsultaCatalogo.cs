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

    public IReadOnlyList<TipoEquipamiento> Consultar(FiltroCatalogo filtro)
    {
        Catalogo catalogo = repositorio.Obtener();
        return catalogo.TiposEquipamiento
            .Where(tipoEquipamiento => filtro.Cumple(tipoEquipamiento))
            .ToList();
    }
}
