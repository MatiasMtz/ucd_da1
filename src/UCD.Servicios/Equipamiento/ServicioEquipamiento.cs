using UCD.Dominio.Equipamiento;
using UCD.Dominio.Usuarios;
using UCD.Servicios.Excepciones;

namespace UCD.Servicios.Equipamiento;

public class ServicioEquipamiento : IServicioEquipamiento
{
    private readonly IRepositorioCatalogo repositorio;

    public ServicioEquipamiento(IRepositorioCatalogo repositorio)
    {
        ValidarRepositorioNoNulo(repositorio);

        this.repositorio = repositorio;
    }

    public void CambiarNombreCatalogo(Usuario solicitante, string nombre)
    {
        repositorio.Obtener().Nombre = nombre;
    }

    private void ValidarRepositorioNoNulo(IRepositorioCatalogo repositorio)
    {
        if (repositorio is null)
        {
            throw new RepositorioNuloExcepcion("El repositorio es obligatorio");
        }
    }
}
