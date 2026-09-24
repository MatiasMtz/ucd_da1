using UCD.Dominio.Excepciones;

namespace UCD.Dominio.Equipamiento;

public class TipoEquipamiento
{
    private const int LargoMinimoNombre = 3;
    
    private string nombre;
    public string Nombre
    {
        get => nombre;
        set
        {
            if (value.Length < LargoMinimoNombre)
            {
                throw new NombreInvalidoExcepcion($"El nombre debe tener al menos {LargoMinimoNombre} caracteres");
            }

            if (value.Length > 80)
            {
                throw new NombreInvalidoExcepcion("El nombre no puede tener más de 80 caracteres");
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