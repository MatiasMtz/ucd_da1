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
            if (value is null)
            {
                throw new DatosInvalidosExcepcion("El nombre es obligatorio");
            }

            if (value.Length < LargoMinimoNombre)
            {
                throw new DatosInvalidosExcepcion($"El nombre del catálogo tiene que tener al menos {LargoMinimoNombre} caracteres");
            }

            if (value.Length > LargoMaximoNombre)
            {
                throw new DatosInvalidosExcepcion($"El nombre del catálogo tiene que tener menos de {LargoMaximoNombre} caracteres"); 
            }

            nombre = value;
        }
    }
}