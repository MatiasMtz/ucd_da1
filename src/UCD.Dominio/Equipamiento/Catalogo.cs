using UCD.Dominio.Excepciones;

namespace UCD.Dominio.Equipamiento;

public class Catalogo
{
    private const int LargoMinimoNombre = 3;
    private const int LargoMaximoNombre = 80;
    
    private string nombre = null!;

    public required string Nombre
    {
        get => nombre;
        set
        {
            ValidarNombre(value);
            nombre = value;
        }
    }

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
            throw new DatosInvalidosExcepcion($"El nombre del catálogo tiene que tener menos de {LargoMaximoNombre} caracteres"); 
        }
    }

    private static void ValidarLargoMinimoNombre(string value)
    {
        if (value.Length < LargoMinimoNombre)
        {
            throw new DatosInvalidosExcepcion($"El nombre del catálogo tiene que tener al menos {LargoMinimoNombre} caracteres");
        }
    }

    private static void ValidarNombreNoNulo(string value)
    {
        if (value is null)
        {
            throw new DatosInvalidosExcepcion("El nombre es obligatorio");
        }
    }
}