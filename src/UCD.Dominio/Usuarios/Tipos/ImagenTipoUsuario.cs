using UCD.Dominio.Excepciones;

namespace UCD.Dominio.Usuarios.Tipos;

public class ImagenTipoUsuario
{
    private const int BytesPorKilobyte = 1024;

    private const int PesoMaximoEnBytes = 200 * BytesPorKilobyte;

    private byte[] FirmaPng => new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A };

    private byte[] FirmaJpeg => new byte[] { 0xFF, 0xD8, 0xFF };

    public ImagenTipoUsuario(string base64)
    {
        ValidarNoNula(base64);
        var bytes = Decodificar(base64);
        ValidarFormato(bytes);
        ValidarPeso(bytes);
        Base64 = base64;
    }

    public string Base64 { get; private set; }

    private void ValidarNoNula(string base64)
    {
        if (base64 is null)
        {
            throw new ImagenTipoUsuarioInvalidaExcepcion("La imagen es obligatoria");
        }
    }

    private byte[] Decodificar(string base64)
    {
        try
        {
            return Convert.FromBase64String(base64);
        }
        catch (FormatException)
        {
            throw new ImagenTipoUsuarioInvalidaExcepcion("La imagen debe estar codificada en base64");
        }
    }

    private void ValidarFormato(byte[] bytes)
    {
        if (!EmpiezaCon(bytes, FirmaPng) && !EmpiezaCon(bytes, FirmaJpeg))
        {
            throw new ImagenTipoUsuarioInvalidaExcepcion("La imagen debe ser PNG o JPEG");
        }
    }

    private bool EmpiezaCon(byte[] bytes, byte[] firma)
    {
        if (bytes.Length < firma.Length)
        {
            return false;
        }

        for (var posicion = 0; posicion < firma.Length; posicion++)
        {
            if (bytes[posicion] != firma[posicion])
            {
                return false;
            }
        }

        return true;
    }

    private void ValidarPeso(byte[] bytes)
    {
        if (bytes.Length > PesoMaximoEnBytes)
        {
            throw new ImagenTipoUsuarioInvalidaExcepcion(
                $"La imagen puede pesar hasta {PesoMaximoEnBytes / BytesPorKilobyte} KB");
        }
    }
}
