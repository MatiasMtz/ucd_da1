using UCD.Dominio.Equipamiento;

namespace UCD.Dominio.Devoluciones;

public class CondicionDañada : CondicionDevolucion
{
    public override void AplicarA(UnidadFisica unidad)
    {
        unidad.EnviarAMantenimiento();
    }
}
