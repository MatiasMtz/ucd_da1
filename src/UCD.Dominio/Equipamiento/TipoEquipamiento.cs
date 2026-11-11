using UCD.Dominio.Excepciones;

namespace UCD.Dominio.Equipamiento;

public class TipoEquipamiento
{
    private const int LargoMinimoNombre = 3;
    public const int LargoMaximoNombre = 80;
    public const int LargoMaximoDescripcion = 300;
    private readonly List<UnidadFisica> unidadesFisicas = new();
    private string? descripcion;
    private int duracionMaximaDias;

    private string nombre = null!;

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

    public Catalogo? Catalogo { get; private set; }

    public IReadOnlyList<UnidadFisica> UnidadesFisicas => unidadesFisicas;

    public void Discontinuar()
    {
        Estado = EstadoTipoEquipamiento.Discontinuado;
    }

    public void Activar()
    {
        Estado = EstadoTipoEquipamiento.Activo;
    }

    public bool EstaActivo()
    {
        return Estado == EstadoTipoEquipamiento.Activo;
    }

    public bool EstaEnCatalogoEliminado()
    {
        return Catalogo?.EstaEliminado == true;
    }

    public void AgregarUnidadFisica(UnidadFisica unidad)
    {
        ValidarUnidadNoNula(unidad);
        ValidarQueEsteActivo();
        ValidarCatalogoNoEliminado();
        unidadesFisicas.Add(unidad);
    }

    internal void AsignarCatalogo(Catalogo catalogo)
    {
        ValidarQueNoTengaCatalogo(catalogo);
        Catalogo = catalogo;
    }

    private void ValidarQueEsteActivo()
    {
        if (!EstaActivo())
            throw new TipoEquipamientoDiscontinuadoExcepcion(
                "No se pueden agregar unidades a un tipo de equipamiento discontinuado");
    }

    private void ValidarCatalogoNoEliminado()
    {
        if (Catalogo?.EstaEliminado == true)
        {
            throw new DatosInvalidosExcepcion("No se pueden agregar unidades a un tipo de un catálogo eliminado");
        }
    }

    private void ValidarUnidadNoNula(UnidadFisica unidad)
    {
        if (unidad is null) throw new UnidadFisicaNulaExcepcion("La unidad física es obligatoria");
    }

    public bool TieneUnidadFisica(UnidadFisica unidad)
    {
        return unidadesFisicas.Contains(unidad);
    }

    public int CantidadUnidadesEn(EstadoUnidadFisica estado)
    {
        return UnidadesFisicasEn(estado).Count;
    }

    public IReadOnlyList<UnidadFisica> UnidadesFisicasEn(EstadoUnidadFisica estado)
    {
        return unidadesFisicas
            .Where(unidad => unidad.Estado == estado)
            .OrderBy(unidad => unidad.Identificacion)
            .ToList();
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
            throw new DatosInvalidosExcepcion($"El nombre no puede tener más de {LargoMaximoNombre} caracteres");
    }

    private void ValidarLargoMinimoNombre(string nombre)
    {
        if (nombre.Length < LargoMinimoNombre)
            throw new DatosInvalidosExcepcion($"El nombre debe tener al menos {LargoMinimoNombre} caracteres");
    }

    private void ValidarNombreNoNulo(string nombre)
    {
        if (nombre is null) throw new DatosInvalidosExcepcion("El nombre es obligatorio");
    }

    private void ValidarDescripcion(string? descripcion)
    {
        if (descripcion is not null) ValidarLargoMaximoDescripcion(descripcion);
    }

    private void ValidarLargoMaximoDescripcion(string descripcion)
    {
        if (descripcion.Length > LargoMaximoDescripcion)
            throw new DatosInvalidosExcepcion(
                $"La descripción no puede tener más de {LargoMaximoDescripcion} caracteres");
    }

    private void ValidarDuracionMaximaDias(int duracionEnDias)
    {
        if (duracionEnDias <= 0) throw new DatosInvalidosExcepcion("La duración debe ser mayor que cero");
    }

    private void ValidarQueNoTengaCatalogo(Catalogo catalogo)
    {
        if (Catalogo is not null)
            throw new DatosInvalidosExcepcion("El tipo de equipamiento ya pertenece a un catálogo");
    }
}
