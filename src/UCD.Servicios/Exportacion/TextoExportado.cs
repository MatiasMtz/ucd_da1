using System.Globalization;
using UCD.Dominio.Usuarios;

namespace UCD.Servicios.Exportacion;

internal static class TextoExportado
{
    private const string FormatoFechaHora = "yyyy-MM-dd HH:mm";
    private const string FormatoFecha = "yyyy-MM-dd";

    public static string Numero(int numero)
    {
        return numero.ToString(CultureInfo.InvariantCulture);
    }

    public static string FechaHora(DateTime fechaHora)
    {
        return fechaHora.ToString(FormatoFechaHora, CultureInfo.InvariantCulture);
    }

    public static string Fecha(DateTime fecha)
    {
        return fecha.ToString(FormatoFecha, CultureInfo.InvariantCulture);
    }

    public static string NombreDe(Usuario? usuario)
    {
        return usuario is null ? string.Empty : $"{usuario.Nombre} {usuario.Apellido}";
    }
}
