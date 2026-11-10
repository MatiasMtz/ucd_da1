using UCD.Dominio.Equipamiento;
using UCD.Dominio.Usuarios;

namespace UCD.Servicios.Equipamiento;

public interface IServicioEquipamiento
{
    Catalogo ObtenerCatalogo(Usuario solicitante);

    void CambiarNombreCatalogo(Usuario solicitante, string nombre);

    void CambiarNombreCatalogo(Usuario solicitante, Catalogo catalogo, string nombre);

    TipoEquipamiento RegistrarTipo(Usuario solicitante, string nombre, string? descripcion, int duracionMaximaDias,
        bool aprobacionPrevia, Categoria categoria);

    TipoEquipamiento RegistrarTipo(Usuario solicitante, Catalogo catalogo, string nombre, string? descripcion,
        int duracionMaximaDias, bool aprobacionPrevia, Categoria categoria);

    void ModificarTipo(Usuario solicitante, Catalogo catalogo, TipoEquipamiento tipo, string nombre,
        string? descripcion, int duracionMaximaDias, bool aprobacionPrevia, Categoria categoria);

    void Discontinuar(Usuario solicitante, TipoEquipamiento tipo);

    void Reactivar(Usuario solicitante, TipoEquipamiento tipo);

    IReadOnlyList<TipoEquipamiento> BuscarTipos(Usuario solicitante, string? texto, Categoria? categoria);

    IReadOnlyList<TipoEquipamiento> BuscarTipos(Usuario solicitante, Catalogo catalogo, string? texto,
        Categoria? categoria);

    UnidadFisica RegistrarUnidad(Usuario solicitante, TipoEquipamiento tipo, string identificacion, string ubicacion,
        string? numeroSerie);

    UnidadFisica RegistrarUnidad(Usuario solicitante, Catalogo catalogo, TipoEquipamiento tipo, string identificacion,
        string ubicacion, string? numeroSerie);

    void ModificarUnidad(Usuario solicitante, UnidadFisica unidad, string ubicacion, string? numeroSerie,
        string? observaciones);

    void ModificarUnidad(Usuario solicitante, Catalogo catalogo, UnidadFisica unidad, string ubicacion,
        string? numeroSerie, string? observaciones);

    void EnviarAMantenimiento(Usuario solicitante, UnidadFisica unidad);

    void MarcarDisponible(Usuario solicitante, UnidadFisica unidad);

    void DarDeBaja(Usuario solicitante, UnidadFisica unidad);
}
