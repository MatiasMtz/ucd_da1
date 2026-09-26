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
}