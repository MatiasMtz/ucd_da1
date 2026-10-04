namespace UCD.Dominio.Equipamiento;

public class InventarioDeEquipamiento
{
    public int Disponibles { get; }
    public int Prestadas { get; }
    public int EnMantenimiento { get; }
    public int DadasDeBaja { get; }

    public int Total => Disponibles + Prestadas + EnMantenimiento + DadasDeBaja;

    public string NombreTipo { get; }
    public Categoria Categoria { get; }

    public InventarioDeEquipamiento(TipoEquipamiento tipoEquipamiento)
    {
        Disponibles = tipoEquipamiento.CantidadUnidadesEn(EstadoUnidadFisica.Disponible);
        Prestadas = tipoEquipamiento.CantidadUnidadesEn(EstadoUnidadFisica.Prestada);
        EnMantenimiento = tipoEquipamiento.CantidadUnidadesEn(EstadoUnidadFisica.EnMantenimiento);
        DadasDeBaja = tipoEquipamiento.CantidadUnidadesEn(EstadoUnidadFisica.DadaDeBaja);
        NombreTipo = tipoEquipamiento.Nombre;
        Categoria = tipoEquipamiento.Categoria;
    }
}
