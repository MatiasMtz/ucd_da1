using UCD.Dominio.Equipamiento;

namespace UCD.Dominio.Devoluciones;

public class CondicionSinObservaciones : CondicionDevolucion
{
    public override void AplicarA(UnidadFisica unidad)
    {
        unidad.MarcarDisponible();
    }
}
