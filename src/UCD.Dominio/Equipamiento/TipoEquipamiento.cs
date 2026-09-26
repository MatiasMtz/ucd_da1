using UCD.Dominio.Excepciones;

namespace UCD.Dominio.Equipamiento;

public class TipoEquipamiento
{
    private const int LargoMinimoNombre = 3;
    private const int LargoMaximoNombre = 80;
    private const int LargoMaximoDescripcion = 300;
    
    private string nombre = null!;
    private string? descripcion;
    private int duracionMaximaDias;

    public required string Nombre
    {
        get => nombre;
        set
        {
            ValidarNombre(value);

            nombre = value;
        }
    }
    
    public string? Descripcion
    {
        get => descripcion;
        set
        {
            ValidarDescripcion(value);
            
            descripcion = value;
        }
    }
    public required int DuracionMaximaDias 
    { 
        get => duracionMaximaDias;
        set
        {
            ValidarDuracionMaximaDias(value);
            duracionMaximaDias = value;
        }
    }
    public bool AprobacionPrevia { get; set; }
    public required Categoria Categoria { get; set; }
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
            throw new DatosInvalidosExcepcion($"El nombre no puede tener más de {LargoMaximoNombre} caracteres");
        }
    }

    private static void ValidarLargoMinimoNombre(string value)
    {
        if (value.Length < LargoMinimoNombre)
        {
            throw new DatosInvalidosExcepcion($"El nombre debe tener al menos {LargoMinimoNombre} caracteres");
        }
    }

    private static void ValidarNombreNoNulo(string value)
    {
        if (value is null)
        {
            throw new DatosInvalidosExcepcion("El nombre es obligatorio");
        }
    }

    private static void ValidarDescripcion(string? value)
    {
        if (value is not null)
        {
            ValidarLargoMaximoDescripcion(value);
        }
    }
    
    private static void ValidarLargoMaximoDescripcion(string value)
    {
        if (value.Length > LargoMaximoDescripcion)
        {
            throw new DatosInvalidosExcepcion($"La descripción no puede tener más de {LargoMaximoDescripcion} caracteres");
        }
    }

    private static void ValidarDuracionMaximaDias(int value)
    {
        if (value <= 0)
        {
            throw new DatosInvalidosExcepcion("La duración debe ser mayor que cero");
        }
    }

    public void Discontinuar()
    {
        Estado = EstadoTipoEquipamiento.Discontinuado;
    }

    public void Activar()
    {
        Estado = EstadoTipoEquipamiento.Activo;
    }
}