using UCD.Dominio.Equipamiento;

namespace UCD.Dominio.Devoluciones;

public abstract class CondicionDevolucion
{
    public abstract string Nombre { get; }

    public abstract void AplicarA(UnidadFisica unidad);
}
