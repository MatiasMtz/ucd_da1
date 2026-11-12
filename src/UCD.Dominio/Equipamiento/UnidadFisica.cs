using System.Text.RegularExpressions;
using UCD.Dominio.Excepciones;

namespace UCD.Dominio.Equipamiento;

public class UnidadFisica
{
    private const string FormatoIdentificacion = "^[A-Z]{3}-[0-9]{4}$";
    private const int LargoMinimoUbicacion = 3;
    public const int LargoIdentificacion = 8;
    public const int LargoMaximoUbicacion = 80;
    public const int LargoMaximoNumeroSerie = 50;
    public const int LargoMaximoObservaciones = 300;

    public int Id { get; private set; }

    public string Identificacion { get; private set; }
    public string Ubicacion { get; private set; }
    public string? NumeroSerie { get; private set; }
    public EstadoUnidadFisica Estado { get; private set; }
    public string? Observaciones { get; private set; }

    public UnidadFisica(string identificacion, string ubicacion, string? numeroSerie)
    {
        Identificacion = identificacion;
        Ubicacion = ubicacion;
        NumeroSerie = NormalizarNumeroSerie(numeroSerie);
        Estado = EstadoUnidadFisica.Disponible;
        ValidarIdentificacion();
        ValidarUbicacion(Ubicacion);
        ValidarNumeroSerie(NumeroSerie);
    }

    public void ActualizarUbicacion(string ubicacion)
    {
        ValidarUbicacion(ubicacion);
        Ubicacion = ubicacion;
    }

    public void ActualizarNumeroSerie(string? numeroSerie)
    {
        var numeroSerieNormalizado = NormalizarNumeroSerie(numeroSerie);
        ValidarNumeroSerie(numeroSerieNormalizado);
        NumeroSerie = numeroSerieNormalizado;
    }

    public void ActualizarObservaciones(string? observaciones)
    {
        ValidarObservaciones(observaciones);
        Observaciones = observaciones;
    }

    public void Prestar()
    {
        ValidarQueEsteDisponibleParaPrestar();
        Estado = EstadoUnidadFisica.Prestada;
    }

    public void EnviarAMantenimiento()
    {
        ValidarQueNoEsteDadaDeBaja();
        Estado = EstadoUnidadFisica.EnMantenimiento;
    }

    public void DarDeBaja()
    {
        ValidarQueNoEstePrestadaParaDarDeBaja();
        Estado = EstadoUnidadFisica.DadaDeBaja;
    }

    public void MarcarDisponible()
    {
        ValidarQueNoEsteDadaDeBaja();
        Estado = EstadoUnidadFisica.Disponible;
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

    private void ValidarUbicacion(string ubicacion)
    {
        ValidarUbicacionNoNula(ubicacion);
        ValidarLargoMinimoUbicacion(ubicacion);
        ValidarLargoMaximoUbicacion(ubicacion);
    }

    private void ValidarUbicacionNoNula(string ubicacion)
    {
        if (ubicacion is null)
        {
            throw new UbicacionInvalidaExcepcion("La ubicación es obligatoria");
        }
    }

    private void ValidarLargoMinimoUbicacion(string ubicacion)
    {
        if (ubicacion.Trim().Length < LargoMinimoUbicacion)
        {
            throw new UbicacionInvalidaExcepcion($"La ubicación debe tener al menos {LargoMinimoUbicacion} caracteres");
        }
    }

    private void ValidarLargoMaximoUbicacion(string ubicacion)
    {
        if (ubicacion.Length > LargoMaximoUbicacion)
        {
            throw new UbicacionInvalidaExcepcion($"La ubicación no puede tener más de {LargoMaximoUbicacion} caracteres");
        }
    }

    private void ValidarQueEsteDisponibleParaPrestar()
    {
        if (Estado != EstadoUnidadFisica.Disponible)
        {
            throw new CambioDeEstadoInvalidoExcepcion("Solo se puede prestar una unidad disponible");
        }
    }

    private void ValidarQueNoEstePrestadaParaDarDeBaja()
    {
        if (Estado == EstadoUnidadFisica.Prestada)
        {
            throw new CambioDeEstadoInvalidoExcepcion("No se puede dar de baja una unidad prestada");
        }
    }

    private void ValidarQueNoEsteDadaDeBaja()
    {
        if (Estado == EstadoUnidadFisica.DadaDeBaja)
        {
            throw new CambioDeEstadoInvalidoExcepcion("Una unidad dada de baja no puede cambiar de estado");
        }
    }

    private string? NormalizarNumeroSerie(string? numeroSerie)
    {
        return string.IsNullOrWhiteSpace(numeroSerie) ? null : numeroSerie;
    }

    private void ValidarNumeroSerie(string? numeroSerie)
    {
        if (numeroSerie is not null && numeroSerie.Length > LargoMaximoNumeroSerie)
        {
            throw new NumeroSerieInvalidoExcepcion($"El número de serie no puede tener más de {LargoMaximoNumeroSerie} caracteres");
        }
    }

    private void ValidarObservaciones(string? observaciones)
    {
        if (observaciones is not null && observaciones.Length > LargoMaximoObservaciones)
        {
            throw new ObservacionesInvalidasExcepcion($"Las observaciones no pueden tener más de {LargoMaximoObservaciones} caracteres");
        }
    }
}
