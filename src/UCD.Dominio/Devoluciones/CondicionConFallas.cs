using UCD.Dominio.Equipamiento;

namespace UCD.Dominio.Devoluciones;

public class CondicionConFallas : CondicionDevolucion
{
    public override string Nombre => "Con fallas";

    public override void AplicarA(UnidadFisica unidad)
    {
        unidad.EnviarAMantenimiento();
    }
}
