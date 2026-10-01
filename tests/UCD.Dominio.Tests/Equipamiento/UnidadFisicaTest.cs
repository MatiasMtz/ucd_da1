using UCD.Dominio.Equipamiento;
using UCD.Dominio.Excepciones;

namespace UCD.Dominio.Tests.Equipamiento;

[TestClass]
public class UnidadFisicaTest
{
    private const string IdentificacionValida = "EQP-0042";
    private const string UbicacionValida = "Depósito Central";
    private const string NumeroSerieValido = "SN-123456";
    private const int LargoMaximoNumeroSerie = 50;
    private const int LargoMaximoObservaciones = 300;

    private UnidadFisica CrearUnidadValida()
    {
        return new UnidadFisica(IdentificacionValida, UbicacionValida, NumeroSerieValido);
    }

    [TestMethod]
    public void Constructor_DatosValidos_AsignaIdentificacion()
    {
        var unidad = CrearUnidadValida();

        Assert.AreEqual(IdentificacionValida, unidad.Identificacion);
    }

    [TestMethod]
    public void Constructor_DatosValidos_AsignaUbicacion()
    {
        var unidad = CrearUnidadValida();

        Assert.AreEqual(UbicacionValida, unidad.Ubicacion);
    }

    [TestMethod]
    public void Constructor_DatosValidos_AsignaNumeroSerie()
    {
        var unidad = CrearUnidadValida();

        Assert.AreEqual(NumeroSerieValido, unidad.NumeroSerie);
    }

    [TestMethod]
    public void Constructor_SinNumeroSerie_NumeroSerieEsNulo()
    {
        var unidad = new UnidadFisica(IdentificacionValida, UbicacionValida, null);

        Assert.IsNull(unidad.NumeroSerie);
    }

    [TestMethod]
    public void Constructor_IdentificacionNula_LanzaIdentificacionInvalidaExcepcion()
    {
        string identificacionNula = null!;

        Assert.ThrowsExactly<IdentificacionInvalidaExcepcion>(
            () => new UnidadFisica(identificacionNula, UbicacionValida, NumeroSerieValido));
    }

    [TestMethod]
    public void Constructor_IdentificacionEnMinusculas_LanzaIdentificacionInvalidaExcepcion()
    {
        var identificacionEnMinusculas = "eqp-0042";

        Assert.ThrowsExactly<IdentificacionInvalidaExcepcion>(
            () => new UnidadFisica(identificacionEnMinusculas, UbicacionValida, NumeroSerieValido));
    }

    [TestMethod]
    public void Constructor_IdentificacionSinGuion_LanzaIdentificacionInvalidaExcepcion()
    {
        var identificacionSinGuion = "EQP0042";

        Assert.ThrowsExactly<IdentificacionInvalidaExcepcion>(
            () => new UnidadFisica(identificacionSinGuion, UbicacionValida, NumeroSerieValido));
    }

    [TestMethod]
    public void Constructor_IdentificacionCon3Digitos_LanzaIdentificacionInvalidaExcepcion()
    {
        var identificacionCon3Digitos = "EQP-042";

        Assert.ThrowsExactly<IdentificacionInvalidaExcepcion>(
            () => new UnidadFisica(identificacionCon3Digitos, UbicacionValida, NumeroSerieValido));
    }

    [TestMethod]
    public void Constructor_UbicacionNula_LanzaUbicacionInvalidaExcepcion()
    {
        string ubicacionNula = null!;

        Assert.ThrowsExactly<UbicacionInvalidaExcepcion>(
            () => new UnidadFisica(IdentificacionValida, ubicacionNula, NumeroSerieValido));
    }

    [TestMethod]
    public void Constructor_UbicacionConMenosDe3Caracteres_LanzaUbicacionInvalidaExcepcion()
    {
        var ubicacionDe2Caracteres = "AB";

        Assert.ThrowsExactly<UbicacionInvalidaExcepcion>(
            () => new UnidadFisica(IdentificacionValida, ubicacionDe2Caracteres, NumeroSerieValido));
    }

    [TestMethod]
    public void Constructor_UbicacionConMasDe80Caracteres_LanzaUbicacionInvalidaExcepcion()
    {
        var ubicacionDe81Caracteres = new string('a', 81);

        Assert.ThrowsExactly<UbicacionInvalidaExcepcion>(
            () => new UnidadFisica(IdentificacionValida, ubicacionDe81Caracteres, NumeroSerieValido));
    }

    [TestMethod]
    public void Constructor_DatosValidos_EstadoEsDisponible()
    {
        var unidad = CrearUnidadValida();

        Assert.AreEqual(EstadoUnidadFisica.Disponible, unidad.Estado);
    }

    [TestMethod]
    public void Prestar_UnidadDisponible_EstadoEsPrestada()
    {
        var unidad = CrearUnidadValida();

        unidad.Prestar();

        Assert.AreEqual(EstadoUnidadFisica.Prestada, unidad.Estado);
    }

    [TestMethod]
    public void EnviarAMantenimiento_UnidadDisponible_EstadoEsEnMantenimiento()
    {
        var unidad = CrearUnidadValida();

        unidad.EnviarAMantenimiento();

        Assert.AreEqual(EstadoUnidadFisica.EnMantenimiento, unidad.Estado);
    }

    [TestMethod]
    public void Prestar_UnidadEnMantenimiento_LanzaCambioDeEstadoInvalidoExcepcion()
    {
        var unidad = CrearUnidadValida();
        unidad.EnviarAMantenimiento();

        Assert.ThrowsExactly<CambioDeEstadoInvalidoExcepcion>(() => unidad.Prestar());
    }

    [TestMethod]
    public void Prestar_UnidadPrestada_LanzaCambioDeEstadoInvalidoExcepcion()
    {
        var unidad = CrearUnidadValida();
        unidad.Prestar();

        Assert.ThrowsExactly<CambioDeEstadoInvalidoExcepcion>(() => unidad.Prestar());
    }

    [TestMethod]
    public void DarDeBaja_UnidadDisponible_EstadoEsDadaDeBaja()
    {
        var unidad = CrearUnidadValida();

        unidad.DarDeBaja();

        Assert.AreEqual(EstadoUnidadFisica.DadaDeBaja, unidad.Estado);
    }

    [TestMethod]
    public void DarDeBaja_UnidadPrestada_LanzaCambioDeEstadoInvalidoExcepcion()
    {
        var unidad = CrearUnidadValida();
        unidad.Prestar();

        Assert.ThrowsExactly<CambioDeEstadoInvalidoExcepcion>(() => unidad.DarDeBaja());
    }

    [TestMethod]
    public void MarcarDisponible_UnidadEnMantenimiento_EstadoEsDisponible()
    {
        var unidad = CrearUnidadValida();
        unidad.EnviarAMantenimiento();

        unidad.MarcarDisponible();

        Assert.AreEqual(EstadoUnidadFisica.Disponible, unidad.Estado);
    }

    [TestMethod]
    public void MarcarDisponible_UnidadDadaDeBaja_LanzaCambioDeEstadoInvalidoExcepcion()
    {
        var unidad = CrearUnidadValida();
        unidad.DarDeBaja();

        Assert.ThrowsExactly<CambioDeEstadoInvalidoExcepcion>(() => unidad.MarcarDisponible());
    }

    [TestMethod]
    public void Prestar_UnidadDadaDeBaja_LanzaCambioDeEstadoInvalidoExcepcion()
    {
        var unidad = CrearUnidadValida();
        unidad.DarDeBaja();

        Assert.ThrowsExactly<CambioDeEstadoInvalidoExcepcion>(() => unidad.Prestar());
    }

    [TestMethod]
    public void Constructor_DatosValidos_SinObservaciones()
    {
        var unidad = CrearUnidadValida();

        Assert.IsNull(unidad.Observaciones);
    }

    [TestMethod]
    public void ActualizarObservaciones_TextoValido_AsignaObservaciones()
    {
        var unidad = CrearUnidadValida();
        var observaciones = "Tiene la tapa rayada";

        unidad.ActualizarObservaciones(observaciones);

        Assert.AreEqual(observaciones, unidad.Observaciones);
    }

    [TestMethod]
    public void EnviarAMantenimiento_UnidadDadaDeBaja_LanzaCambioDeEstadoInvalidoExcepcion()
    {
        var unidad = CrearUnidadValida();
        unidad.DarDeBaja();

        Assert.ThrowsExactly<CambioDeEstadoInvalidoExcepcion>(() => unidad.EnviarAMantenimiento());
    }

    [TestMethod]
    public void MarcarDisponible_UnidadDadaDeBajaPasandoPorMantenimiento_LanzaCambioDeEstadoInvalidoExcepcion()
    {
        var unidad = CrearUnidadValida();
        unidad.DarDeBaja();

        Assert.ThrowsExactly<CambioDeEstadoInvalidoExcepcion>(() =>
        {
            unidad.EnviarAMantenimiento();
            unidad.MarcarDisponible();
        });
    }

    [TestMethod]
    public void ActualizarUbicacion_UbicacionValida_AsignaUbicacion()
    {
        var unidad = CrearUnidadValida();
        var nuevaUbicacion = "Laboratorio 3";

        unidad.ActualizarUbicacion(nuevaUbicacion);

        Assert.AreEqual(nuevaUbicacion, unidad.Ubicacion);
    }

    [TestMethod]
    public void ActualizarUbicacion_UbicacionConMenosDe3Caracteres_LanzaUbicacionInvalidaExcepcion()
    {
        var unidad = CrearUnidadValida();

        Assert.ThrowsExactly<UbicacionInvalidaExcepcion>(() => unidad.ActualizarUbicacion("AB"));
    }

    [TestMethod]
    public void ActualizarNumeroSerie_NumeroSerieValido_AsignaNumeroSerie()
    {
        var unidad = CrearUnidadValida();
        var nuevoNumeroSerie = "SN-999999";

        unidad.ActualizarNumeroSerie(nuevoNumeroSerie);

        Assert.AreEqual(nuevoNumeroSerie, unidad.NumeroSerie);
    }

    [TestMethod]
    public void ActualizarNumeroSerie_Nulo_QuitaNumeroSerie()
    {
        var unidad = CrearUnidadValida();

        unidad.ActualizarNumeroSerie(null);

        Assert.IsNull(unidad.NumeroSerie);
    }

    [TestMethod]
    public void Constructor_NumeroSerieConMasDe50Caracteres_LanzaNumeroSerieInvalidoExcepcion()
    {
        var numeroSerieDe51Caracteres = new string('A', LargoMaximoNumeroSerie + 1);

        Assert.ThrowsExactly<NumeroSerieInvalidoExcepcion>(
            () => new UnidadFisica(IdentificacionValida, UbicacionValida, numeroSerieDe51Caracteres));
    }

    [TestMethod]
    public void ActualizarNumeroSerie_NumeroSerieConMasDe50Caracteres_LanzaNumeroSerieInvalidoExcepcion()
    {
        var unidad = CrearUnidadValida();
        var numeroSerieDe51Caracteres = new string('A', LargoMaximoNumeroSerie + 1);

        Assert.ThrowsExactly<NumeroSerieInvalidoExcepcion>(
            () => unidad.ActualizarNumeroSerie(numeroSerieDe51Caracteres));
    }

    [TestMethod]
    public void ActualizarObservaciones_ObservacionesConMasDe300Caracteres_LanzaObservacionesInvalidasExcepcion()
    {
        var unidad = CrearUnidadValida();
        var observacionesDe301Caracteres = new string('A', LargoMaximoObservaciones + 1);

        Assert.ThrowsExactly<ObservacionesInvalidasExcepcion>(
            () => unidad.ActualizarObservaciones(observacionesDe301Caracteres));
    }

    [TestMethod]
    public void ActualizarObservaciones_Nulas_QuitaObservaciones()
    {
        var unidad = CrearUnidadValida();
        unidad.ActualizarObservaciones("Tiene la tapa rayada");

        unidad.ActualizarObservaciones(null);

        Assert.IsNull(unidad.Observaciones);
    }

    [TestMethod]
    public void Constructor_NumeroSerieDe50Caracteres_AsignaNumeroSerie()
    {
        var numeroSerieDe50Caracteres = new string('A', LargoMaximoNumeroSerie);

        var unidad = new UnidadFisica(IdentificacionValida, UbicacionValida, numeroSerieDe50Caracteres);

        Assert.AreEqual(numeroSerieDe50Caracteres, unidad.NumeroSerie);
    }

    [TestMethod]
    public void ActualizarObservaciones_ObservacionesDe300Caracteres_AsignaObservaciones()
    {
        var unidad = CrearUnidadValida();
        var observacionesDe300Caracteres = new string('A', LargoMaximoObservaciones);

        unidad.ActualizarObservaciones(observacionesDe300Caracteres);

        Assert.AreEqual(observacionesDe300Caracteres, unidad.Observaciones);
    }

    [TestMethod]
    public void Constructor_NumeroSerieVacio_NumeroSerieEsNulo()
    {
        var unidad = new UnidadFisica(IdentificacionValida, UbicacionValida, "");

        Assert.IsNull(unidad.NumeroSerie);
    }

    [TestMethod]
    public void ActualizarNumeroSerie_NumeroSerieSoloEspacios_NumeroSerieEsNulo()
    {
        var unidad = CrearUnidadValida();

        unidad.ActualizarNumeroSerie("   ");

        Assert.IsNull(unidad.NumeroSerie);
    }

    [TestMethod]
    public void Constructor_UbicacionSoloEspacios_LanzaUbicacionInvalidaExcepcion()
    {
        var ubicacionSoloEspacios = "   ";

        Assert.ThrowsExactly<UbicacionInvalidaExcepcion>(
            () => new UnidadFisica(IdentificacionValida, ubicacionSoloEspacios, NumeroSerieValido));
    }

    [TestMethod]
    public void ActualizarUbicacion_UbicacionSoloEspacios_LanzaUbicacionInvalidaExcepcion()
    {
        var unidad = CrearUnidadValida();
        var ubicacionSoloEspacios = "   ";

        Assert.ThrowsExactly<UbicacionInvalidaExcepcion>(() => unidad.ActualizarUbicacion(ubicacionSoloEspacios));
    }

    [TestMethod]
    public void ActualizarNumeroSerie_NumeroSerieDe50Caracteres_AsignaNumeroSerie()
    {
        var unidad = CrearUnidadValida();
        var numeroSerieDe50Caracteres = new string('A', LargoMaximoNumeroSerie);

        unidad.ActualizarNumeroSerie(numeroSerieDe50Caracteres);

        Assert.AreEqual(numeroSerieDe50Caracteres, unidad.NumeroSerie);
    }
}
