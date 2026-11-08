using UCD.Dominio.Excepciones;

namespace UCD.Dominio.Usuarios.Tipos;

public abstract class TipoUsuario
{
    private const int LargoMaximoDescripcion = 100;

    private const int MinimoUnidadesPorCatalogo = 1;

    private const int MaximoUnidadesPorCatalogo = 100;

    private const int MinimoPrestamosConcurrentes = 1;

    private const int MaximoPrestamosConcurrentes = 20;

    private const int BytesPorKilobyte = 1024;

    private const int PesoMaximoImagenEnBytes = 200 * BytesPorKilobyte;

    protected const int SinPrestamos = 0;

    protected const int SinLimite = int.MaxValue;

    private byte[] FirmaPng => [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];

    private byte[] FirmaJpeg => [0xFF, 0xD8, 0xFF];

    protected abstract IReadOnlySet<Permiso> Permisos { get; }

    protected virtual bool TopesConfigurables => false;

    protected TipoUsuario(int maxUnidadesPorCatalogo, int maxPrestamosConcurrentes)
    {
        MaxUnidadesPorCatalogo = maxUnidadesPorCatalogo;
        MaxPrestamosConcurrentes = maxPrestamosConcurrentes;
    }

    public int MaxUnidadesPorCatalogo { get; private set; }

    public int MaxPrestamosConcurrentes { get; private set; }

    public string? Descripcion { get; private set; }

    public string? Imagen { get; private set; }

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

    public void ActualizarImagen(string imagen)
    {
        ValidarImagenNoNula(imagen);
        var bytes = DecodificarImagen(imagen);
        ValidarFormatoImagen(bytes);
        ValidarPesoImagen(bytes);
        Imagen = imagen;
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
        if (maxUnidadesPorCatalogo < MinimoUnidadesPorCatalogo)
        {
            throw new TopeInvalidoExcepcion(
                $"El máximo de unidades por catálogo debe ser al menos {MinimoUnidadesPorCatalogo}");
        }
    }

    private void ValidarMaximoUnidades(int maxUnidadesPorCatalogo)
    {
        if (maxUnidadesPorCatalogo > MaximoUnidadesPorCatalogo)
        {
            throw new TopeInvalidoExcepcion(
                $"El máximo de unidades por catálogo puede ser hasta {MaximoUnidadesPorCatalogo}");
        }
    }

    private void ValidarMinimoPrestamos(int maxPrestamosConcurrentes)
    {
        if (maxPrestamosConcurrentes < MinimoPrestamosConcurrentes)
        {
            throw new TopeInvalidoExcepcion(
                $"El máximo de préstamos concurrentes debe ser al menos {MinimoPrestamosConcurrentes}");
        }
    }

    private void ValidarMaximoPrestamos(int maxPrestamosConcurrentes)
    {
        if (maxPrestamosConcurrentes > MaximoPrestamosConcurrentes)
        {
            throw new TopeInvalidoExcepcion(
                $"El máximo de préstamos concurrentes puede ser hasta {MaximoPrestamosConcurrentes}");
        }
    }

    private void ValidarImagenNoNula(string imagen)
    {
        if (imagen is null)
        {
            throw new ImagenTipoUsuarioInvalidaExcepcion("La imagen es obligatoria");
        }
    }

    private byte[] DecodificarImagen(string imagen)
    {
        var bytes = new byte[imagen.Length];
        if (!Convert.TryFromBase64String(imagen, bytes, out var cantidadDeBytes))
        {
            throw new ImagenTipoUsuarioInvalidaExcepcion("La imagen debe estar codificada en base64");
        }

        return bytes[..cantidadDeBytes];
    }

    private void ValidarFormatoImagen(byte[] bytes)
    {
        if (!EmpiezaCon(bytes, FirmaPng) && !EmpiezaCon(bytes, FirmaJpeg))
        {
            throw new ImagenTipoUsuarioInvalidaExcepcion("La imagen debe ser PNG o JPEG");
        }
    }

    private bool EmpiezaCon(byte[] bytes, byte[] firma)
    {
        return bytes.AsSpan().StartsWith(firma);
    }

    private void ValidarPesoImagen(byte[] bytes)
    {
        if (bytes.Length > PesoMaximoImagenEnBytes)
        {
            throw new ImagenTipoUsuarioInvalidaExcepcion(
                $"La imagen puede pesar hasta {PesoMaximoImagenEnBytes / BytesPorKilobyte} KB");
        }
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
}
