using UCD.Dominio.Equipamiento;

namespace UCD.Servicios.Equipamiento;

public class FiltroCatalogo
{
    public Categoria? Categoria { get; set; }
    public EstadoTipoEquipamiento? Estado { get; set; }

    public int? MinimoDisponibles { get; set; }

    public bool Cumple(TipoEquipamiento tipoEquipamiento)
    {
        return CumpleCategoria(tipoEquipamiento) && CumpleEstado(tipoEquipamiento) && CumpleMinimoDisponible(tipoEquipamiento);
    }

    private bool CumpleCategoria(TipoEquipamiento tipoEquipamiento)
    {
        return Categoria is null || tipoEquipamiento.Categoria == Categoria;
    }

    private bool CumpleEstado(TipoEquipamiento tipoEquipamiento)
    {
        return tipoEquipamiento.Estado == (Estado ?? EstadoTipoEquipamiento.Activo);
    }

    private bool CumpleMinimoDisponible(TipoEquipamiento tipoEquipamiento)
    {
        return MinimoDisponibles is null ||
               tipoEquipamiento.CantidadUnidadesEn(EstadoUnidadFisica.Disponible) >= MinimoDisponibles;
    }
}
