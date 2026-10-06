using UCD.Dominio.Equipamiento;

namespace UCD.Dominio.Devoluciones;

public class CondicionConFallas : CondicionDevolucion
{
    public override void AplicarA(UnidadFisica unidad)
    {
        unidad.EnviarAMantenimiento();
    }
}
