namespace UCD.Dominio.Equipamiento;

public interface IRepositorioCatalogo
{
    void Guardar(Catalogo catalogo);
    Catalogo Obtener();
}
