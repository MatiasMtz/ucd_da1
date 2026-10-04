using UCD.Dominio.Equipamiento;
using UCD.Dominio.Usuarios;
using UCD.Servicios.Excepciones;

namespace UCD.Servicios.Equipamiento;

public class ServicioConsultaInventario
{
    private readonly IRepositorioCatalogo repositorio;

    public ServicioConsultaInventario(IRepositorioCatalogo repositorio)
    {
        ValidarRepositorioNoNulo(repositorio);

        this.repositorio = repositorio;
    }

    public InventarioDeEquipamiento ConsultarPorTipo(Usuario usuario, TipoEquipamiento tipoEquipamiento)
    {
        return new InventarioDeEquipamiento(tipoEquipamiento);
    }

    private void ValidarRepositorioNoNulo(IRepositorioCatalogo repositorio)
    {
        if (repositorio is null)
        {
            throw new RepositorioNuloExcepcion("El repositorio es obligatorio");
        }
    }
}
