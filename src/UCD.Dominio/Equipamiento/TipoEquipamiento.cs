using UCD.Dominio.Excepciones;

namespace UCD.Dominio.Equipamiento;

public class TipoEquipamiento
{
    private string nombre;
    public string Nombre
    {
        get => nombre;
        set
        {
            if (value.Length < 3)
            {
                throw new NombreInvalidoExcepcion("El nombre debe tener al menos 3 caracteres");
            }
            nombre = value;
        }
    }
    public string Descripcion { get; set; }
    public int DuracionMaximaDias { get; set; }
    public bool AprobacionPrevia { get; set; }
    public Categoria Categoria { get; set; }
    public EstadoTipoEquipamiento Estado { get; private set; } = EstadoTipoEquipamiento.Activo;
}