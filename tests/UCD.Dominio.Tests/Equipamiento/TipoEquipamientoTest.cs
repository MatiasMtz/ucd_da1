using UCD.Dominio.Equipamiento;
using UCD.Dominio.Excepciones;

namespace UCD.Dominio.Tests.Equipamiento;

[TestClass]
public class TipoEquipamientoTest
{
    private const string NombreValido = "Notebook";
    private const string DescripcionValida = "Descripcion";
    private const int DuracionMaxValida = 5;
    private const bool AprobacionPreviaValida = false;
    private const Categoria CategoriaValida = Categoria.Computacion;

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

        Assert.AreEqual(EstadoTipoEquipamiento.Activo,  tipoEquipamiento.Estado);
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
    public void AgregarUnidadFisica_Nula_LanzaArgumentNullException()
    {
        var nuevoTipoEquipamiento = CrearTipoEquipamientoValido();

        Assert.ThrowsExactly<ArgumentNullException>(() => nuevoTipoEquipamiento.AgregarUnidadFisica(null!));

    }

    [TestMethod]
    public void AgregarUnidadFisica_TipoDiscontinuado_LanzaDatosInvalidosExcepcion()
    {
        var nuevoTipoEquipamiento = CrearTipoEquipamientoValido();
        nuevoTipoEquipamiento.Discontinuar();
        var unidad = CrearUnidadFisicaValida("EQP-0042");

        Assert.ThrowsExactly<DatosInvalidosExcepcion>(() => nuevoTipoEquipamiento.AgregarUnidadFisica(unidad));
    }

    [TestMethod]
    public void CantidadUnidadesFisicasDisponibles_ConUnidadesEnDistintosEstados_DevuelveSoloLasDisponibles()
    {
        var nuevoTipoEquipamiento = CrearTipoEquipamientoValido();
        var unidad1 = CrearUnidadFisicaValida("EQP-0042");
        var unidad2 = CrearUnidadFisicaValida("EQP-0043");
        var unidad3 = CrearUnidadFisicaValida("EQP-0044");
        unidad2.Prestar();
        unidad3.EnviarAMantenimiento();
        nuevoTipoEquipamiento.AgregarUnidadFisica(unidad1);
        nuevoTipoEquipamiento.AgregarUnidadFisica(unidad2);
        nuevoTipoEquipamiento.AgregarUnidadFisica(unidad3);

        Assert.AreEqual(1, nuevoTipoEquipamiento.CantidadUnidadesFisicasDisponibles());
    }

    [TestMethod]
    public void CantidadUnidadesFisicasPrestadas_ConUnidadesEnDistintosEstados_DevuelveSoloLasPrestadas()
    {
        var nuevoTipoEquipamiento = CrearTipoEquipamientoValido();
        var unidad1 = CrearUnidadFisicaValida("EQP-0042");
        var unidad2 = CrearUnidadFisicaValida("EQP-0043");
        var unidad3 = CrearUnidadFisicaValida("EQP-0044");
        unidad2.Prestar();
        unidad3.EnviarAMantenimiento();
        nuevoTipoEquipamiento.AgregarUnidadFisica(unidad1);
        nuevoTipoEquipamiento.AgregarUnidadFisica(unidad2);
        nuevoTipoEquipamiento.AgregarUnidadFisica(unidad3);

        Assert.AreEqual(1, nuevoTipoEquipamiento.CantidadUnidadesFisicasPrestadas());
    }

    [TestMethod]
    public void CantidadUnidadesFisicasEnMantenimiento_ConUnidadesEnDistintosEstados_DevuelveSoloEnMantenimiento()
    {
        var nuevoTipoEquipamiento = CrearTipoEquipamientoValido();
        var unidad1 = CrearUnidadFisicaValida("EQP-0042");
        var unidad2 = CrearUnidadFisicaValida("EQP-0043");
        var unidad3 = CrearUnidadFisicaValida("EQP-0044");
        unidad2.Prestar();
        unidad3.EnviarAMantenimiento();
        nuevoTipoEquipamiento.AgregarUnidadFisica(unidad1);
        nuevoTipoEquipamiento.AgregarUnidadFisica(unidad2);
        nuevoTipoEquipamiento.AgregarUnidadFisica(unidad3);

        Assert.AreEqual(1, nuevoTipoEquipamiento.CantidadUnidadesFisicasEnMantenimiento());
    }

    [TestMethod]
    public void CantidadUnidadesFisicasDadasDeBaja_ConUnidadesEnDistintosEstados_DevuelveSoloDadasDeBaja()
    {
        var nuevoTipoEquipamiento = CrearTipoEquipamientoValido();
        var unidad1 = CrearUnidadFisicaValida("EQP-0042");
        var unidad2 = CrearUnidadFisicaValida("EQP-0043");
        var unidad3 = CrearUnidadFisicaValida("EQP-0044");
        var unidad4 =  CrearUnidadFisicaValida("EQP-0045");
        unidad2.Prestar();
        unidad3.EnviarAMantenimiento();
        unidad4.DarDeBaja();
        nuevoTipoEquipamiento.AgregarUnidadFisica(unidad1);
        nuevoTipoEquipamiento.AgregarUnidadFisica(unidad2);
        nuevoTipoEquipamiento.AgregarUnidadFisica(unidad3);
        nuevoTipoEquipamiento.AgregarUnidadFisica(unidad4);

        Assert.AreEqual(1, nuevoTipoEquipamiento.CantidadUnidadesFisicasDadasDeBaja());
    }
}
