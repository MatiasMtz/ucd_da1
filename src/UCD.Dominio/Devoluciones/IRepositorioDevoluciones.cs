namespace UCD.Dominio.Devoluciones;

public interface IRepositorioDevoluciones
{
    void Agregar(Devolucion devolucion);
    IReadOnlyList<Devolucion> ObtenerTodas();
    IReadOnlyList<Devolucion> ObtenerEntre(DateTime desde, DateTime hasta);
}
