using UCD.Dominio.Excepciones;

namespace UCD.Dominio.Equipamiento;

public class Catalogo
{
    private const int LargoMinimoNombre = 3;
    private const int LargoMaximoNombre = 80;
    
    private string nombre = null!;
    private readonly List<TipoEquipamiento> tiposEquipamiento = new();

    public int Id { get; private set; }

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

    public bool EstaEliminado { get; private set; }

    public void AgregarTipoEquipamiento(TipoEquipamiento tipoEquipamiento)
    {
        ValidarTipoEquipamientoNoNulo(tipoEquipamiento);
        tipoEquipamiento.AsignarCatalogo(this);
        tiposEquipamiento.Add(tipoEquipamiento);
    }

    public void Eliminar()
    {
        EstaEliminado = true;
    }

    private void ValidarTipoEquipamientoNoNulo(TipoEquipamiento tipoEquipamiento)
    {
        if (tipoEquipamiento is null)
        {
            throw new TipoEquipamientoNuloExcepcion("El tipo de equipamiento es obligatorio");
        }
    }

    private void ValidarNombre(string nombre)
    {
        ValidarNombreNoNulo(nombre);
        ValidarLargoMinimoNombre(nombre);
        ValidarLargoMaximoNombre(nombre);
    }

    private void ValidarLargoMaximoNombre(string nombre)
    {
        if (nombre.Length > LargoMaximoNombre)
        {
            throw new DatosInvalidosExcepcion($"El nombre del catálogo no puede tener más de {LargoMaximoNombre} caracteres"); 
        }
    }

    private void ValidarLargoMinimoNombre(string nombre)
    {
        if (nombre.Length < LargoMinimoNombre)
        {
            throw new DatosInvalidosExcepcion($"El nombre del catálogo debe tener al menos {LargoMinimoNombre} caracteres");
        }
    }

    private void ValidarNombreNoNulo(string nombre)
    {
        if (nombre is null)
        {
            throw new DatosInvalidosExcepcion("El nombre es obligatorio");
        }
    }
}
