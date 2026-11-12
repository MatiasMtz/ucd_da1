using UCD.Dominio.Equipamiento;
using UCD.Dominio.Excepciones;

namespace UCD.Dominio.Tests.Equipamiento;

[TestClass]
public class TipoEquipamientoTest
{
    private const string NombreValido = "Notebook";
    private const string DescripcionValida = "Descripcion";
    private const int DuracionMaxValida = 5;
    private const bool AprobacionPreviaValida = true;
    private const Categoria CategoriaValida = Categoria.Computacion;
    private const int CantidadUnidadesFisicasDisponibles = 4;
    private const int CantidadUnidadesFisicasPrestadas = 3;
    private const int CantidadUnidadesFisicasEnMantenimiento = 2;
    private const int CantidadUnidadesFisicasDadasDeBaja = 1;


    private static TipoEquipamiento CrearTipoEquipamientoValido()
    {
        TipoEquipamiento tipoEquipamiento = new TipoEquipamiento 
        {
            Nombre = NombreValido, 
            Descripcion = DescripcionValida,
            DuracionMaximaDias = DuracionMaxValida,
            AprobacionPrevia = AprobacionPreviaValida, 
            Categoria = CategoriaValida
        };
        return tipoEquipamiento;
    }

    private static UnidadFisica CrearUnidadFisicaValida(string identificacion)
    {
        var unidad = new UnidadFisica(identificacion, "Depósito Central", "PF3A7X21");
        return unidad;
    }

    private static TipoEquipamiento CrearTipoConUnidadesEnDistintosEstados()
    {
        var nuevoTipoEquipamiento = CrearTipoEquipamientoValido();

        var unidad1 = CrearUnidadFisicaValida("EQP-0042");
        var unidad2 = CrearUnidadFisicaValida("EQP-0043");
        var unidad3 = CrearUnidadFisicaValida("EQP-0044");
        var unidad4 = CrearUnidadFisicaValida("EQP-0045");
        nuevoTipoEquipamiento.AgregarUnidadFisica(unidad1);
        nuevoTipoEquipamiento.AgregarUnidadFisica(unidad2);
        nuevoTipoEquipamiento.AgregarUnidadFisica(unidad3);
        nuevoTipoEquipamiento.AgregarUnidadFisica(unidad4);

        var unidad5 = CrearUnidadFisicaValida("EQP-0046");
        var unidad6 = CrearUnidadFisicaValida("EQP-0047");
        var unidad7 = CrearUnidadFisicaValida("EQP-0048");
        unidad5.Prestar();
        unidad6.Prestar();
        unidad7.Prestar();
        nuevoTipoEquipamiento.AgregarUnidadFisica(unidad5);
        nuevoTipoEquipamiento.AgregarUnidadFisica(unidad6);
        nuevoTipoEquipamiento.AgregarUnidadFisica(unidad7);

        var unidad8 = CrearUnidadFisicaValida("EQP-0049");
        var unidad9 = CrearUnidadFisicaValida("EQP-0050");
        unidad8.EnviarAMantenimiento();
        unidad9.EnviarAMantenimiento();
        nuevoTipoEquipamiento.AgregarUnidadFisica(unidad8);
        nuevoTipoEquipamiento.AgregarUnidadFisica(unidad9);

        var unidad10 = CrearUnidadFisicaValida("EQP-0051");
        unidad10.DarDeBaja();
        nuevoTipoEquipamiento.AgregarUnidadFisica(unidad10);

        return nuevoTipoEquipamiento;
    }
    
    [TestMethod]
    public void Constructor_DatosValidos_AsignaNombre()
    {
        var tipoEquipamiento = CrearTipoEquipamientoValido();

        Assert.AreEqual(NombreValido, tipoEquipamiento.Nombre);
    }
    
    [TestMethod]
    public void Constructor_DatosValidos_EquipamientoQuedaActivo()
    {
        var tipoEquipamiento = CrearTipoEquipamientoValido();

        Assert.AreEqual(EstadoTipoEquipamiento.Activo, tipoEquipamiento.Estado);
    }

    [TestMethod]
    public void Constructor_DatosValidos_AsignaAprobacionPrevia()
    {
        var tipoEquipamiento = CrearTipoEquipamientoValido();

        Assert.AreEqual(AprobacionPreviaValida, tipoEquipamiento.AprobacionPrevia);
    }

    [TestMethod]
    public void Discontinuar_EquipamientoActivo_EstadoQuedaEnDiscontinuado()
    {
        var tipoEquipamiento = CrearTipoEquipamientoValido();
        tipoEquipamiento.Discontinuar();
        
        Assert.AreEqual(EstadoTipoEquipamiento.Discontinuado, tipoEquipamiento.Estado);
    }

    [TestMethod]
    public void Activar_EquipamientoDiscontinuado_EstadoQuedaEnActivo()
    {
        var tipoEquipamiento = CrearTipoEquipamientoValido();
        tipoEquipamiento.Discontinuar();
        
        tipoEquipamiento.Activar();
        
        Assert.AreEqual(EstadoTipoEquipamiento.Activo, tipoEquipamiento.Estado);
    }

    [TestMethod]
    public void EstaActivo_EquipamientoRecienCreado_DevuelveTrue()
    {
        var tipoEquipamiento = CrearTipoEquipamientoValido();
        
        Assert.IsTrue(tipoEquipamiento.EstaActivo());
    }
    
    [TestMethod]
    public void EstaActivo_EquipamientoDiscontinuado_DevuelveFalse()
    {
        var tipoEquipamiento = CrearTipoEquipamientoValido();
        tipoEquipamiento.Discontinuar();
        
        Assert.IsFalse(tipoEquipamiento.EstaActivo());
    }

    [TestMethod]
    public void Nombre_ConMenosDe3Caracteres_LanzaDatosInvalidosExcepcion()
    {
        var nombreDe2Caracteres = "TT";
        var tipoEquipamiento = CrearTipoEquipamientoValido();

        Assert.ThrowsExactly<DatosInvalidosExcepcion>(() => tipoEquipamiento.Nombre = nombreDe2Caracteres);
    }
    
    [TestMethod]
    public void Nombre_ConMasDe80Caracteres_LanzaDatosInvalidosExcepcion()
    {
        var nombreDe81Caracteres = new string('T', 81);
        var tipoEquipamiento = CrearTipoEquipamientoValido();

        Assert.ThrowsExactly<DatosInvalidosExcepcion>(() => tipoEquipamiento.Nombre = nombreDe81Caracteres);
    }
    
    [TestMethod]
    public void Nombre_NombreNulo_LanzaDatosInvalidosExcepcion()
    {
        var tipoEquipamiento = CrearTipoEquipamientoValido();

        Assert.ThrowsExactly<DatosInvalidosExcepcion>(() => tipoEquipamiento.Nombre = null!);
    }

    [TestMethod]
    public void Descripcion_ConMasDe300Caracteres_LanzaDatosInvalidosExcepcion()
    {
        var descripcionDe301Caracteres = new string('T', 301);
        var tipoEquipamiento = CrearTipoEquipamientoValido();
        
        Assert.ThrowsExactly<DatosInvalidosExcepcion>(() => tipoEquipamiento.Descripcion = descripcionDe301Caracteres);
    }
    
    [TestMethod]
    public void Descripcion_ValorNulo_AceptaNulo()
    {
        var tipoEquipamiento = CrearTipoEquipamientoValido();
        tipoEquipamiento.Descripcion = null;
        
        Assert.IsNull(tipoEquipamiento.Descripcion);
    }

    [TestMethod]
    public void DuracionMaximaDias_ConValorCero_LanzaDatosInvalidosExcepcion()
    {
        var tipoEquipamiento = CrearTipoEquipamientoValido();
        var duracionCero = 0;
        
        Assert.ThrowsExactly<DatosInvalidosExcepcion>(() => tipoEquipamiento.DuracionMaximaDias = duracionCero);
    }

    [TestMethod]
    public void Nombre_ConLargoMinimo_SeAsigna()
    {
        var nombreDe3Caracteres = "TTT";
        var tipoEquipamiento = CrearTipoEquipamientoValido();
        
        tipoEquipamiento.Nombre = nombreDe3Caracteres;
        
        Assert.AreEqual(nombreDe3Caracteres, tipoEquipamiento.Nombre);
    }
    
    [TestMethod]
    public void Nombre_ConLargoMaximo_SeAsigna()
    {
        var nombreDe80Caracteres = new string('T', 80);
        var tipoEquipamiento = CrearTipoEquipamientoValido();
        
        tipoEquipamiento.Nombre = nombreDe80Caracteres;
        
        Assert.AreEqual(nombreDe80Caracteres, tipoEquipamiento.Nombre);
    }
    
    [TestMethod]
    public void Descripcion_ConLargoMaximo_SeAsigna()
    {
        var descripcionDe300Caracteres = new string('T', 300);
        var tipoEquipamiento = CrearTipoEquipamientoValido();
        
        tipoEquipamiento.Descripcion = descripcionDe300Caracteres;
        
        Assert.AreEqual(descripcionDe300Caracteres, tipoEquipamiento.Descripcion);
    }
    
    [TestMethod]
    public void DuracionMaximaDias_ConValorMinimo_SeAsigna()
    {
        var duracionMinima = 1;
        var tipoEquipamiento = CrearTipoEquipamientoValido();
        
        tipoEquipamiento.DuracionMaximaDias = duracionMinima;
        
        Assert.AreEqual(duracionMinima, tipoEquipamiento.DuracionMaximaDias);
    }

    [TestMethod]
    public void Constructor_DatosValidos_NoTieneUnidadesFisicas()
    {
        var nuevoTipoEquipamiento = CrearTipoEquipamientoValido();

        Assert.IsEmpty(nuevoTipoEquipamiento.UnidadesFisicas);
    }

    [TestMethod]
    public void AgregarUnidadFisica_UnidadValida_SeGuardaEnElTipo()
    {
        var nuevoTipoEquipamiento = CrearTipoEquipamientoValido();
        var unidad = CrearUnidadFisicaValida("EQP-0042");

        nuevoTipoEquipamiento.AgregarUnidadFisica(unidad);

        Assert.AreEqual(unidad, nuevoTipoEquipamiento.UnidadesFisicas[0]);
    }

    [TestMethod]
    public void AgregarUnidadFisica_Nula_UnidadFisicaNulaExcepcion()
    {
        var nuevoTipoEquipamiento = CrearTipoEquipamientoValido();

        Assert.ThrowsExactly<UnidadFisicaNulaExcepcion>(() => nuevoTipoEquipamiento.AgregarUnidadFisica(null!));

    }

    [TestMethod]
    public void AgregarUnidadFisica_TipoDiscontinuado_LanzaTipoEquipamientoDiscontinuadoExcepcion()
    {
        var nuevoTipoEquipamiento = CrearTipoEquipamientoValido();
        nuevoTipoEquipamiento.Discontinuar();
        var unidad = CrearUnidadFisicaValida("EQP-0042");

        Assert.ThrowsExactly<TipoEquipamientoDiscontinuadoExcepcion>(() => nuevoTipoEquipamiento.AgregarUnidadFisica(unidad));
    }

    [TestMethod]
    public void CantidadUnidadesFisicasDisponibles_ConUnidadesEnDistintosEstados_DevuelveSoloLasDisponibles()
    {
        var nuevoTipoEquipamiento = CrearTipoConUnidadesEnDistintosEstados();

        Assert.AreEqual(CantidadUnidadesFisicasDisponibles, nuevoTipoEquipamiento.CantidadUnidadesEn(EstadoUnidadFisica.Disponible));
    }

    [TestMethod]
    public void CantidadUnidadesFisicasPrestadas_ConUnidadesEnDistintosEstados_DevuelveSoloLasPrestadas()
    {
        var nuevoTipoEquipamiento = CrearTipoConUnidadesEnDistintosEstados();

        Assert.AreEqual(CantidadUnidadesFisicasPrestadas, nuevoTipoEquipamiento.CantidadUnidadesEn(EstadoUnidadFisica.Prestada));
    }

    [TestMethod]
    public void CantidadUnidadesFisicasEnMantenimiento_ConUnidadesEnDistintosEstados_DevuelveSoloEnMantenimiento()
    {
        var nuevoTipoEquipamiento = CrearTipoConUnidadesEnDistintosEstados();

        Assert.AreEqual(CantidadUnidadesFisicasEnMantenimiento, nuevoTipoEquipamiento.CantidadUnidadesEn(EstadoUnidadFisica.EnMantenimiento));
    }

    [TestMethod]
    public void CantidadUnidadesFisicasDadasDeBaja_ConUnidadesEnDistintosEstados_DevuelveSoloDadasDeBaja()
    {
        var nuevoTipoEquipamiento = CrearTipoConUnidadesEnDistintosEstados();

        Assert.AreEqual(CantidadUnidadesFisicasDadasDeBaja, nuevoTipoEquipamiento.CantidadUnidadesEn(EstadoUnidadFisica.DadaDeBaja));
    }

    [TestMethod]
    public void UnidadesFisicasEn_EstadoDisponible_DevuelveSoloLasDisponibles()
    {
        var estadoBuscado = EstadoUnidadFisica.Disponible;
        var nuevoTipoEquipamiento = CrearTipoConUnidadesEnDistintosEstados();

        var unidadesFisicasDisponibles = nuevoTipoEquipamiento.UnidadesFisicasEn(estadoBuscado);

        Assert.HasCount(CantidadUnidadesFisicasDisponibles, unidadesFisicasDisponibles);
        Assert.IsTrue(unidadesFisicasDisponibles.All(unidadFisica => unidadFisica.Estado == estadoBuscado));
    }

    [TestMethod]
    public void UnidadesFisicasEn_EstadoDisponible_DevuelveLasUnidadesOrdenadasPorIdentificacion()
    {
        var estadoBuscado = EstadoUnidadFisica.Disponible;
        var identificacionesEsperadas = new List<string> { "EQP-0100", "EQP-0200", "EQP-0300" };
        var nuevoTipoEquipamiento = CrearTipoEquipamientoValido();
        var unidad1 = CrearUnidadFisicaValida("EQP-0300");
        var unidad2 = CrearUnidadFisicaValida("EQP-0100");
        var unidad3 = CrearUnidadFisicaValida("EQP-0200");
        nuevoTipoEquipamiento.AgregarUnidadFisica(unidad1);
        nuevoTipoEquipamiento.AgregarUnidadFisica(unidad2);
        nuevoTipoEquipamiento.AgregarUnidadFisica(unidad3);

        var unidadesFisicasDisponibles = nuevoTipoEquipamiento.UnidadesFisicasEn(estadoBuscado);

        var identificacionesObtenidas = unidadesFisicasDisponibles.Select(unidadFisica => unidadFisica.Identificacion).ToList();
        CollectionAssert.AreEqual(identificacionesEsperadas, identificacionesObtenidas);
    }

    [TestMethod]
    public void TieneUnidadFisica_UnidadAgregada_DevuelveTrue()
    {
        var nuevoTipoEquipamiento = CrearTipoEquipamientoValido();
        var unidad = CrearUnidadFisicaValida("EQP-0042");
        nuevoTipoEquipamiento.AgregarUnidadFisica(unidad);

        var tieneUnidad = nuevoTipoEquipamiento.TieneUnidadFisica(unidad);

        Assert.IsTrue(tieneUnidad);
    }

    [TestMethod]
    public void TieneUnidadFisica_UnidadNoAgregada_DevuelveFalse()
    {
        var nuevoTipoEquipamiento = CrearTipoEquipamientoValido();
        var unidad = CrearUnidadFisicaValida("EQP-0042");

        var tieneUnidad = nuevoTipoEquipamiento.TieneUnidadFisica(unidad);

        Assert.IsFalse(tieneUnidad);
    }

    [TestMethod]
    public void AgregarUnidadFisica_CatalogoEliminado_LanzaCatalogoEliminadoExcepcion()
    {
        var catalogo = new Catalogo { Nombre = "Informática" };
        var tipoEquipamiento = CrearTipoEquipamientoValido();
        catalogo.AgregarTipoEquipamiento(tipoEquipamiento);
        catalogo.Eliminar();
        var unidad = CrearUnidadFisicaValida("EQP-0042");

        Assert.ThrowsExactly<CatalogoEliminadoExcepcion>(() => tipoEquipamiento.AgregarUnidadFisica(unidad));
    }
}
