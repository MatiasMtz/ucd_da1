using UCD.Dominio.Excepciones;

namespace UCD.Dominio.Usuarios.Tipos;

public abstract class TipoUsuario
{
    public const int LargoMaximoDescripcion = 100;

    private const int MinimoPermitidoUnidades = 1;

    private const int MaximoPermitidoUnidades = 100;

    private const int MinimoPermitidoPrestamos = 1;

    private const int MaximoPermitidoPrestamos = 20;

    protected const int SinPrestamos = 0;

    protected const int SinLimite = int.MaxValue;

    protected abstract IReadOnlySet<Permiso> Permisos { get; }

    protected virtual bool TopesConfigurables => false;

    public int Id { get; private set; }

    public abstract string Nombre { get; }

    public int MaxUnidadesPorCatalogo { get; private set; }

    public int MaxPrestamosConcurrentes { get; private set; }

    public string? Descripcion { get; private set; }

    public string? Imagen { get; private set; }

    protected TipoUsuario(int maxUnidadesPorCatalogo, int maxPrestamosConcurrentes)
    {
        MaxUnidadesPorCatalogo = maxUnidadesPorCatalogo;
        MaxPrestamosConcurrentes = maxPrestamosConcurrentes;
    }

    public bool TienePermiso(Permiso permiso)
    {
        return Permisos.Contains(permiso);
    }

    public void ActualizarDescripcion(string descripcion)
    {
        ValidarDescripcionNoNula(descripcion);
        ValidarDescripcionNoVacia(descripcion);
        ValidarLargoMaximoDescripcion(descripcion);
        Descripcion = descripcion;
    }

    private void ValidarDescripcionNoNula(string descripcion)
    {
        if (descripcion is null)
        {
            throw new DescripcionTipoUsuarioInvalidaExcepcion("La descripción es obligatoria");
        }
    }

    private void ValidarDescripcionNoVacia(string descripcion)
    {
        if (string.IsNullOrWhiteSpace(descripcion))
        {
            throw new DescripcionTipoUsuarioInvalidaExcepcion("La descripción no puede estar vacía");
        }
    }

    private void ValidarLargoMaximoDescripcion(string descripcion)
    {
        if (descripcion.Length > LargoMaximoDescripcion)
        {
            throw new DescripcionTipoUsuarioInvalidaExcepcion(
                $"La descripción puede tener hasta {LargoMaximoDescripcion} caracteres");
        }
    }

    public void ActualizarImagen(string imagen)
    {
        Imagen = new ImagenTipoUsuario(imagen).Base64;
    }

    public bool PuedeConfigurarTopes()
    {
        return TopesConfigurables;
    }

    public void ActualizarTopes(int maxUnidadesPorCatalogo, int maxPrestamosConcurrentes)
    {
        ValidarTopesConfigurables();
        ValidarMinimoUnidades(maxUnidadesPorCatalogo);
        ValidarMaximoUnidades(maxUnidadesPorCatalogo);
        ValidarMinimoPrestamos(maxPrestamosConcurrentes);
        ValidarMaximoPrestamos(maxPrestamosConcurrentes);
        MaxUnidadesPorCatalogo = maxUnidadesPorCatalogo;
        MaxPrestamosConcurrentes = maxPrestamosConcurrentes;
    }

    private void ValidarTopesConfigurables()
    {
        if (!TopesConfigurables)
        {
            throw new TopesNoConfigurablesExcepcion("Los topes de este tipo de usuario no se pueden modificar");
        }
    }

    private void ValidarMinimoUnidades(int maxUnidadesPorCatalogo)
    {
        if (maxUnidadesPorCatalogo < MinimoPermitidoUnidades)
        {
            throw new TopeInvalidoExcepcion(
                $"El máximo de unidades por catálogo debe ser al menos {MinimoPermitidoUnidades}");
        }
    }

    private void ValidarMaximoUnidades(int maxUnidadesPorCatalogo)
    {
        if (maxUnidadesPorCatalogo > MaximoPermitidoUnidades)
        {
            throw new TopeInvalidoExcepcion(
                $"El máximo de unidades por catálogo puede ser hasta {MaximoPermitidoUnidades}");
        }
    }

    private void ValidarMinimoPrestamos(int maxPrestamosConcurrentes)
    {
        if (maxPrestamosConcurrentes < MinimoPermitidoPrestamos)
        {
            throw new TopeInvalidoExcepcion(
                $"El máximo de préstamos concurrentes debe ser al menos {MinimoPermitidoPrestamos}");
        }
    }

    private void ValidarMaximoPrestamos(int maxPrestamosConcurrentes)
    {
        if (maxPrestamosConcurrentes > MaximoPermitidoPrestamos)
        {
            throw new TopeInvalidoExcepcion(
                $"El máximo de préstamos concurrentes puede ser hasta {MaximoPermitidoPrestamos}");
        }
    }
}
