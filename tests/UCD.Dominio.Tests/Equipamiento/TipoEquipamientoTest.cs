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
        TipoEquipamiento tipoEquipamiento = new TipoEquipamiento();
        tipoEquipamiento.Nombre = NombreValido;
        tipoEquipamiento.Descripcion = DescripcionValida;
        tipoEquipamiento.DuracionMaximaDias = DuracionMaxValida;
        tipoEquipamiento.AprobacionPrevia = AprobacionPreviaValida;
        tipoEquipamiento.Categoria = CategoriaValida;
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
    public void Nombre_ConMenosDe3Caracteres_LanzaNombreInvalidoExcepcion()
    {
        var nombreDe2Caracteres = "TT";
        var tipoEquipamiento = CrearTipoEquipamientoValido();

        Assert.ThrowsExactly<NombreInvalidoExcepcion>(() => tipoEquipamiento.Nombre = nombreDe2Caracteres);
    }
    
    [TestMethod]
    public void Nombre_ConMasDe80Caracteres_LanzaNombreInvalidoExcepcion()
    {
        var nombreDe81Caracteres = new string('T', 81);
        var tipoEquipamiento = CrearTipoEquipamientoValido();

        Assert.ThrowsExactly<NombreInvalidoExcepcion>(() => tipoEquipamiento.Nombre = nombreDe81Caracteres);
    }
    
    [TestMethod]
    public void Nombre_NombreNulo_LanzaNombreInvalidoExcepcion()
    {
        var tipoEquipamiento = CrearTipoEquipamientoValido();

        Assert.ThrowsExactly<NombreInvalidoExcepcion>(() => tipoEquipamiento.Nombre = null!);
    }
}