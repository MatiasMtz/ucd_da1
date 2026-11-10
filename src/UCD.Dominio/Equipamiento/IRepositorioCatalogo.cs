namespace UCD.Dominio.Equipamiento;

public interface IRepositorioCatalogo
{
    void Guardar(Catalogo catalogo);
    Catalogo Obtener();
    void Agregar(Catalogo catalogo);
    void Actualizar(Catalogo catalogo);
    IReadOnlyList<Catalogo> ObtenerNoEliminados();
    Catalogo? ObtenerPorId(int id);
    bool ExisteNombre(string nombre);
    bool ExisteIdentificacion(string identificacion);
    bool ExisteNumeroSerie(string numeroSerie);
}
