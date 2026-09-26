using UCD.Dominio.Excepciones;

namespace UCD.Dominio.Equipamiento;

public class Catalogo
{
    private const int LargoMinimoNombre = 3;
    
    private string nombre = null!;

    public required string Nombre
    {
        get => nombre;
        set
        {
            if (value.Length < LargoMinimoNombre)
            {
                throw new DatosInvalidosExcepcion($"El nombre del catálogo tiene que tener al menos {LargoMinimoNombre} caracteres");
            }

            if (value.Length > 80)
            {
                throw new DatosInvalidosExcepcion("El nombre del catálogo tiene que tener menos de 80 caracteres"); 
            }

            nombre = value;
        }
    }
}