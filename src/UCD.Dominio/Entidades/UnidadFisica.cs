using System.Text.RegularExpressions;
using UCD.Dominio.Enumeraciones;
using UCD.Dominio.Excepciones;

namespace UCD.Dominio.Entidades;

public class UnidadFisica
{
    private const string FormatoIdentificacion = "^[A-Z]{3}-[0-9]{4}$";
    private const int LargoMinimoUbicacion = 3;
    private const int LargoMaximoUbicacion = 80;

    public string Identificacion { get; private set; }
    public string Ubicacion { get; private set; }
    public string? NumeroSerie { get; private set; }
    public EstadoUnidadFisica Estado { get; private set; }
    public string? Observaciones { get; private set; }

    public UnidadFisica(string identificacion, string ubicacion, string? numeroSerie)
    {
        Identificacion = identificacion;
        Ubicacion = ubicacion;
        NumeroSerie = numeroSerie;
        Estado = EstadoUnidadFisica.Disponible;
        ValidarIdentificacion();
        ValidarUbicacion();
    }

    public void ActualizarObservaciones(string observaciones)
    {
        Observaciones = observaciones;
    }

    public void Prestar()
    {
        ValidarQueEsteDisponibleParaPrestar();
        Estado = EstadoUnidadFisica.Prestada;
    }

    public void EnviarAMantenimiento()
    {
        ValidarQueNoEsteDadaDeBajaParaEnviarAMantenimiento();
        Estado = EstadoUnidadFisica.EnMantenimiento;
    }

    public void DarDeBaja()
    {
        ValidarQueNoEstePrestadaParaDarDeBaja();
        Estado = EstadoUnidadFisica.DadaDeBaja;
    }

    public void MarcarDisponible()
    {
        ValidarQueNoEsteDadaDeBajaParaMarcarDisponible();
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

    private void ValidarUbicacion()
    {
        ValidarUbicacionNoNula();
        ValidarLargoMinimoUbicacion();
        ValidarLargoMaximoUbicacion();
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

    private void ValidarLargoMaximoUbicacion()
    {
        if (Ubicacion.Length > LargoMaximoUbicacion)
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

    private void ValidarQueNoEsteDadaDeBajaParaMarcarDisponible()
    {
        if (Estado == EstadoUnidadFisica.DadaDeBaja)
        {
            throw new CambioDeEstadoInvalidoExcepcion("Una unidad dada de baja no puede volver a estar disponible");
        }
    }

    private void ValidarQueNoEsteDadaDeBajaParaEnviarAMantenimiento()
    {
        if (Estado == EstadoUnidadFisica.DadaDeBaja)
        {
            throw new CambioDeEstadoInvalidoExcepcion("Una unidad dada de baja no puede enviarse a mantenimiento");
        }
    }
}
