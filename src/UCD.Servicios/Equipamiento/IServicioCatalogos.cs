using UCD.Dominio.Equipamiento;
using UCD.Dominio.Usuarios;

namespace UCD.Servicios.Equipamiento;

public interface IServicioCatalogos
{
    IReadOnlyList<Catalogo> Listar(Usuario solicitante);
    void CambiarNombre(Usuario solicitante, Catalogo catalogo, string nombre);
}
