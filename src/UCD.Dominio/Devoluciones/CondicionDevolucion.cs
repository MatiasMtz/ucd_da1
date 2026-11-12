using UCD.Dominio.Equipamiento;

namespace UCD.Dominio.Devoluciones;

public abstract class CondicionDevolucion
{
    public virtual string Nombre => string.Empty;

    public abstract void AplicarA(UnidadFisica unidad);
}
