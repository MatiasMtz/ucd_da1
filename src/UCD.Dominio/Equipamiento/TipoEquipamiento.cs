namespace UCD.Dominio.Equipamiento;

public class TipoEquipamiento
{
    public string Nombre { get; set; }
    public string Descripcion { get; set; }
    public int DuracionMaximaDias { get; set; }
    public bool AprobacionPrevia { get; set; }
    public Categoria Categoria { get; set; }
    public EstadoTipoEquipamiento Estado { get; private set; } = EstadoTipoEquipamiento.Activo;
}