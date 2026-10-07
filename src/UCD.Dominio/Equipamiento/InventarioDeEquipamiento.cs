namespace UCD.Dominio.Equipamiento;

public class InventarioDeEquipamiento
{
    public string NombreTipo { get; }
    public Categoria Categoria { get; }
    public EstadoTipoEquipamiento EstadoTipo { get; }

    public int Disponibles { get; }
    public int Prestadas { get; }
    public int EnMantenimiento { get; }
    public int DadasDeBaja { get; }

    public int Total => Disponibles + Prestadas + EnMantenimiento + DadasDeBaja;

    public InventarioDeEquipamiento(TipoEquipamiento tipoEquipamiento)
    {
        NombreTipo = tipoEquipamiento.Nombre;
        Categoria = tipoEquipamiento.Categoria;
        EstadoTipo = tipoEquipamiento.Estado;
        Disponibles = tipoEquipamiento.CantidadUnidadesEn(EstadoUnidadFisica.Disponible);
        Prestadas = tipoEquipamiento.CantidadUnidadesEn(EstadoUnidadFisica.Prestada);
        EnMantenimiento = tipoEquipamiento.CantidadUnidadesEn(EstadoUnidadFisica.EnMantenimiento);
        DadasDeBaja = tipoEquipamiento.CantidadUnidadesEn(EstadoUnidadFisica.DadaDeBaja);
    }
}
