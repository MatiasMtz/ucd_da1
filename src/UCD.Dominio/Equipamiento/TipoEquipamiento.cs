using UCD.Dominio.Excepciones;

namespace UCD.Dominio.Equipamiento;

public class TipoEquipamiento
{
    private const int LargoMinimoNombre = 3;
    private const int LargoMaximoNombre = 80;
    
    private string nombre;
    public string Nombre
    {
        get => nombre;
        set
        {
            if (value is null)
            {
                throw new NombreInvalidoExcepcion("El nombre es obligatorio");
            }
            
            if (value.Length < LargoMinimoNombre)
            {
                throw new NombreInvalidoExcepcion($"El nombre debe tener al menos {LargoMinimoNombre} caracteres");
            }

            if (value.Length > LargoMaximoNombre)
            {
                throw new NombreInvalidoExcepcion($"El nombre no puede tener más de {LargoMaximoNombre} caracteres");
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