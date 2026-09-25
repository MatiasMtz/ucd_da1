using System.Text.RegularExpressions;
using UCD.Dominio.Excepciones;

namespace UCD.Dominio.Entidades;

public class UnidadFisica
{
    private const string FormatoIdentificacion = "^[A-Z]{3}-[0-9]{4}$";
    private const int LargoMinimoUbicacion = 3;

    public string Identificacion { get; private set; }
    public string Ubicacion { get; private set; }
    public string? NumeroSerie { get; private set; }

    public UnidadFisica(string identificacion, string ubicacion, string? numeroSerie)
    {
        Identificacion = identificacion;
        Ubicacion = ubicacion;
        NumeroSerie = numeroSerie;
        ValidarIdentificacion();
        ValidarUbicacion();
    }

    private void ValidarIdentificacion()
    {
        ValidarIdentificacionNoNula();
        ValidarFormatoIdentificacion();
    }

    private void ValidarIdentificacionNoNula()
    {
        if (Identificacion is null)
        {
            throw new IdentificacionInvalidaExcepcion("La identificación es obligatoria");
        }
    }

    private void ValidarFormatoIdentificacion()
    {
        if (!Regex.IsMatch(Identificacion, FormatoIdentificacion))
        {
            throw new IdentificacionInvalidaExcepcion("La identificación debe tener 3 letras mayúsculas, un guion y 4 dígitos");
        }
    }

    private void ValidarUbicacion()
    {
        ValidarUbicacionNoNula();
        ValidarLargoMinimoUbicacion();
    }

    private void ValidarUbicacionNoNula()
    {
        if (Ubicacion is null)
        {
            throw new UbicacionInvalidaExcepcion("La ubicación es obligatoria");
        }
    }

    private void ValidarLargoMinimoUbicacion()
    {
        if (Ubicacion.Length < LargoMinimoUbicacion)
        {
            throw new UbicacionInvalidaExcepcion($"La ubicación debe tener al menos {LargoMinimoUbicacion} caracteres");
        }
    }
}
