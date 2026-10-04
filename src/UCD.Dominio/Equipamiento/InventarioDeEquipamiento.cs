namespace UCD.Dominio.Equipamiento;

public class InventarioDeEquipamiento
{
    public int Disponibles { get; }

    public InventarioDeEquipamiento(TipoEquipamiento tipoEquipamiento)
    {
        Disponibles = tipoEquipamiento.CantidadUnidadesEn(EstadoUnidadFisica.Disponible);
    }
}
