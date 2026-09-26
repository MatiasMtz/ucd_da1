using UCD.Dominio.Excepciones;

namespace UCD.Dominio.Equipamiento;

public class Catalogo
{
    private const int LargoMinimoNombre = 3;
    private const int LargoMaximoNombre = 80;
    
    private string nombre = null!;
    private readonly List<TipoEquipamiento> tiposEquipamiento = new();

    public required string Nombre
    {
        get => nombre;
        set
        {
            ValidarNombre(value);
            nombre = value;
        }
    }
    
    public IReadOnlyList<TipoEquipamiento> TiposEquipamiento => tiposEquipamiento;
    
    public void AgregarTipoEquipamiento(TipoEquipamiento tipoEquipamiento)
    {
        ArgumentNullException.ThrowIfNull(tipoEquipamiento);
        tiposEquipamiento.Add(tipoEquipamiento);
    }

    private static void ValidarNombre(string nombre)
    {
        ValidarNombreNoNulo(nombre);
        ValidarLargoMinimoNombre(nombre);
        ValidarLargoMaximoNombre(nombre);
    }

    private static void ValidarLargoMaximoNombre(string nombre)
    {
        if (nombre.Length > LargoMaximoNombre)
        {
            throw new DatosInvalidosExcepcion($"El nombre del catálogo no puede tener más de {LargoMaximoNombre} caracteres"); 
        }
    }

    private static void ValidarLargoMinimoNombre(string nombre)
    {
        if (nombre.Length < LargoMinimoNombre)
        {
            throw new DatosInvalidosExcepcion($"El nombre del catálogo debe tener al menos {LargoMinimoNombre} caracteres");
        }
    }

    private static void ValidarNombreNoNulo(string nombre)
    {
        if (nombre is null)
        {
            throw new DatosInvalidosExcepcion("El nombre es obligatorio");
        }
    }
}