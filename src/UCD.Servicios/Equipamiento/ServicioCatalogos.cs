using UCD.Dominio.Equipamiento;
using UCD.Dominio.Usuarios;

namespace UCD.Servicios.Equipamiento;

public class ServicioCatalogos : IServicioCatalogos
{
    public ServicioCatalogos(IRepositorioCatalogo repositorio)
    {
    }

    public IReadOnlyList<Catalogo> Listar(Usuario solicitante)
    {
        throw new NotImplementedException();
    }
}
