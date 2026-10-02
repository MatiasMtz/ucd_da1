using UCD.Dominio.Equipamiento;

namespace UCD.Dominio.Devoluciones;

public class DetalleDevolucion
{
    public UnidadFisica Unidad { get; private set; }
    public CondicionDevolucion Condicion { get; private set; }

    public DetalleDevolucion(UnidadFisica unidad, CondicionDevolucion condicion, string? observaciones)
    {
        Unidad = unidad;
        Condicion = condicion;
    }
}
