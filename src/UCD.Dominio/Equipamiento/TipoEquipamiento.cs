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
            ValidarNombre(value);

            nombre = value;
        }
    }
    
    public string Descripcion { get; set; }
    public int DuracionMaximaDias { get; set; }
    public bool AprobacionPrevia { get; set; }
    public Categoria Categoria { get; set; }
    public EstadoTipoEquipamiento Estado { get; private set; } = EstadoTipoEquipamiento.Activo;
    
    private static void ValidarNombre(string value)
    {
        ValidarNombreNoNulo(value);
        ValidarLargoMinimoNombre(value);
        ValidarLargoMaximoNombre(value);
    }

    private static void ValidarLargoMaximoNombre(string value)
    {
        if (value.Length > LargoMaximoNombre)
        {
            throw new NombreInvalidoExcepcion($"El nombre no puede tener más de {LargoMaximoNombre} caracteres");
        }
    }

    private static void ValidarLargoMinimoNombre(string value)
    {
        if (value.Length < LargoMinimoNombre)
        {
            throw new NombreInvalidoExcepcion($"El nombre debe tener al menos {LargoMinimoNombre} caracteres");
        }
    }

    private static void ValidarNombreNoNulo(string value)
    {
        if (value is null)
        {
            throw new NombreInvalidoExcepcion("El nombre es obligatorio");
        }
    }
}