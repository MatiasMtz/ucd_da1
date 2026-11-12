using UCD.Dominio.Excepciones;

namespace UCD.Dominio.Equipamiento;

public class Catalogo
{
    private const int LargoMinimoNombre = 3;
    public const int LargoMaximoNombre = 80;
    private readonly List<TipoEquipamiento> tiposEquipamiento = new();

    private string nombre = null!;

    public int Id { get; private set; }

    public required string Nombre
    {
        get => nombre;
        set
        {
            ValidarNoEliminado();
            ValidarNombre(value);
            nombre = value;
        }
    }

    public IReadOnlyList<TipoEquipamiento> TiposEquipamiento => tiposEquipamiento;

    public bool EstaEliminado { get; private set; }

    public void AgregarTipoEquipamiento(TipoEquipamiento tipoEquipamiento)
    {
        ValidarNoEliminado();
        ValidarTipoEquipamientoNoNulo(tipoEquipamiento);
        ValidarNombreDisponible(tipoEquipamiento.Nombre, null);
        tipoEquipamiento.AsignarCatalogo(this);
        tiposEquipamiento.Add(tipoEquipamiento);
    }

    public void RenombrarTipoEquipamiento(TipoEquipamiento tipoEquipamiento, string nombre)
    {
        ValidarNombreDisponible(nombre, tipoEquipamiento);
        tipoEquipamiento.Nombre = nombre;
    }

    public void Eliminar()
    {
        EstaEliminado = true;
    }

    private void ValidarNoEliminado()
    {
        if (EstaEliminado)
        {
            throw new CatalogoEliminadoExcepcion("No se puede modificar un catálogo eliminado");
        }

    }

    private void ValidarTipoEquipamientoNoNulo(TipoEquipamiento tipoEquipamiento)
    {
        if (tipoEquipamiento is null) throw new TipoEquipamientoNuloExcepcion("El tipo de equipamiento es obligatorio");
    }

    private void ValidarNombreDisponible(string nombre, TipoEquipamiento? tipoQueSeRenombra)
    {
        if (tiposEquipamiento.Any(tipo =>
                tipo != tipoQueSeRenombra && string.Equals(tipo.Nombre, nombre, StringComparison.OrdinalIgnoreCase)))
        {
            throw new DatosInvalidosExcepcion("Ya existe un tipo de equipamiento con ese nombre en el catálogo");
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
            throw new DatosInvalidosExcepcion(
                $"El nombre del catálogo no puede tener más de {LargoMaximoNombre} caracteres");
    }

    private void ValidarLargoMinimoNombre(string nombre)
    {
        if (nombre.Length < LargoMinimoNombre)
            throw new DatosInvalidosExcepcion(
                $"El nombre del catálogo debe tener al menos {LargoMinimoNombre} caracteres");
    }

    private void ValidarNombreNoNulo(string nombre)
    {
        if (nombre is null) throw new DatosInvalidosExcepcion("El nombre es obligatorio");
    }
}
