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
    
    [TestMethod]
    public void Constructor_DatosValidos_AsignaNombre()
    {
        TipoEquipamiento tipoEquipamiento = new TipoEquipamiento();
        tipoEquipamiento.Nombre = NombreValido;
        tipoEquipamiento.Descripcion = DescripcionValida;
        tipoEquipamiento.DuracionMaximaDias = DuracionMaxValida;
        tipoEquipamiento.AprobacionPrevia = AprobacionPreviaValida;
        tipoEquipamiento.Categoria = CategoriaValida;
        
        Assert.AreEqual(NombreValido, tipoEquipamiento.Nombre);
    }
    
    [TestMethod]
    public void Constructor_DatosValidos_EquipamientoQuedaActivo()
    {
        TipoEquipamiento tipoEquipamiento = new TipoEquipamiento();
        tipoEquipamiento.Nombre = NombreValido;
        tipoEquipamiento.Descripcion = DescripcionValida;
        tipoEquipamiento.DuracionMaximaDias = DuracionMaxValida;
        tipoEquipamiento.AprobacionPrevia = AprobacionPreviaValida;
        tipoEquipamiento.Categoria = CategoriaValida;
        
        Assert.AreEqual(EstadoTipoEquipamiento.Activo,  tipoEquipamiento.Estado);
    }
}