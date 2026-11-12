using UCD.Dominio.Equipamiento;

namespace UCD.Dominio.Devoluciones;

public class CondicionSinObservaciones : CondicionDevolucion
{
    public override string Nombre => "Sin observaciones";

    public override void AplicarA(UnidadFisica unidad)
    {
        unidad.MarcarDisponible();
    }
}
