using UCD.Dominio.Equipamiento;
using UCD.Dominio.Usuarios;

namespace UCD.Servicios.Equipamiento;

public interface IServicioCatalogos
{
    IReadOnlyList<Catalogo> Listar(Usuario solicitante);

    void Crear(Usuario solicitante, string nombre);

    void CambiarNombre(Usuario solicitante, Catalogo catalogo, string nombre);

    void Eliminar(Usuario solicitante, Catalogo catalogo);
}
