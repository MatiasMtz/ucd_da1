using UCD.Dominio.Excepciones;

namespace UCD.Dominio.Equipamiento;

public class Catalogo
{
    private string nombre = null!;

    public required string Nombre
    {
        get => nombre;
        set
        {
            if (value.Length < 3)
            {
                throw new DatosInvalidosExcepcion("El nombre del catálogo tiene que tener al menos 3 caracteres");
            }
            nombre = value;
        }
    }
}