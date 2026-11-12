using UCD.Dominio.Equipamiento;
using UCD.Dominio.Excepciones;

namespace UCD.Dominio.Tests.Equipamiento;

[TestClass]
public class CatalogoTest
{
    private const string NombreValido = "Equipamiento UCD";
    private const string OtroNombreCatalogo = "Catálogo Campus Pocitos";
    private const string OtroNombreTipo = "Proyector Epson PowerLite";

    private static Catalogo CrearCatalogoValido()
    {
        var nuevoCatalogo = new Catalogo
        {
            Nombre = NombreValido
        };
        return nuevoCatalogo;
    }

    private static TipoEquipamiento CrearTipoEquipamientoValido()
    {
        return new TipoEquipamiento
        {
            Nombre = "Notebook",
            DuracionMaximaDias = 5,
            AprobacionPrevia = false,
            Categoria = Categoria.Computacion
        };
    }

    [TestMethod]
    public void Constructor_DatosValidos_AsignaNombre()
    {
        var nuevoCatalogo = CrearCatalogoValido();

        Assert.AreEqual(NombreValido, nuevoCatalogo.Nombre);
    }

    [TestMethod]
    public void Constructor_DatosValidos_NoTieneTiposDeEquipamiento()
    {
        var nuevoCatalogo = CrearCatalogoValido();

        Assert.IsEmpty(nuevoCatalogo.TiposEquipamiento);
    }

    [TestMethod]
    public void Nombre_De2Caracteres_LanzaDatosInvalidosExcepcion()
    {
        var nuevoCatalogo = CrearCatalogoValido();
        var nombreInvalido = "TT";

        Assert.ThrowsExactly<DatosInvalidosExcepcion>(() => nuevoCatalogo.Nombre = nombreInvalido);
    }

    [TestMethod]
    public void Nombre_De81Caracteres_LanzaDatosInvalidosExcepcion()
    {
        var nuevoCatalogo = CrearCatalogoValido();
        var nombreInvalido = new string('T', 81);

        Assert.ThrowsExactly<DatosInvalidosExcepcion>(() => nuevoCatalogo.Nombre = nombreInvalido);
    }

    [TestMethod]
    public void Nombre_Nulo_LanzaDatosInvalidosExcepcion()
    {
        var nuevoCatalogo = CrearCatalogoValido();

        Assert.ThrowsExactly<DatosInvalidosExcepcion>(() => nuevoCatalogo.Nombre = null!);
    }

    [TestMethod]
    public void Nombre_ConLargoMinimo_SeAsigna()
    {
        var nuevoCatalogo = CrearCatalogoValido();
        var nombreDe3Caracteres = "TTT";

        nuevoCatalogo.Nombre = nombreDe3Caracteres;

        Assert.AreEqual(nombreDe3Caracteres, nuevoCatalogo.Nombre);
    }

    [TestMethod]
    public void Nombre_ConLargoMaximo_SeAsigna()
    {
        var nuevoCatalogo = CrearCatalogoValido();
        var nombreDe80Caracteres = new string('T', 80);

        nuevoCatalogo.Nombre = nombreDe80Caracteres;

        Assert.AreEqual(nombreDe80Caracteres, nuevoCatalogo.Nombre);
    }

    [TestMethod]
    public void AgregarTipoEquipamiento_TipoValido_SeGuardaEnElCatalogo()
    {
        var nuevoCatalogo = CrearCatalogoValido();
        var tipoEquipamiento = CrearTipoEquipamientoValido();

        nuevoCatalogo.AgregarTipoEquipamiento(tipoEquipamiento);

        Assert.AreEqual(tipoEquipamiento, nuevoCatalogo.TiposEquipamiento[0]);
    }

    [TestMethod]
    public void AgregarTipoEquipamiento_Nulo_LanzaTipoEquipamientoNuloExcepcion()
    {
        var nuevoCatalogo = CrearCatalogoValido();

        Assert.ThrowsExactly<TipoEquipamientoNuloExcepcion>(() => nuevoCatalogo.AgregarTipoEquipamiento(null!));
    }

    [TestMethod]
    public void Constructor_DatosValidos_NoEstaEliminado()
    {
        var nuevoCatalogo = CrearCatalogoValido();

        Assert.IsFalse(nuevoCatalogo.EstaEliminado);
    }

    [TestMethod]
    public void Eliminar_CatalogoActivo_QuedaEliminado()
    {
        var nuevoCatalogo = CrearCatalogoValido();

        nuevoCatalogo.Eliminar();

        Assert.IsTrue(nuevoCatalogo.EstaEliminado);
    }

    [TestMethod]
    public void Nombre_CatalogoEliminado_LanzaCatalogoEliminadoExcepcion()
    {
        var catalogo = CrearCatalogoValido();
        catalogo.Eliminar();

        Assert.ThrowsExactly<CatalogoEliminadoExcepcion>(() => catalogo.Nombre = OtroNombreCatalogo);
    }

    [TestMethod]
    public void AgregarTipoEquipamiento_TipoValido_AsignaElCatalogoAlTipo()
    {
        var nuevoCatalogo = CrearCatalogoValido();
        var tipoEquipamiento = CrearTipoEquipamientoValido();

        nuevoCatalogo.AgregarTipoEquipamiento(tipoEquipamiento);

        Assert.AreEqual(nuevoCatalogo, tipoEquipamiento.Catalogo);
    }

    [TestMethod]
    public void AgregarTipoEquipamiento_TipoDeOtroCatalogo_LanzaDatosInvalidosExcepcion()
    {
        var otroCatalogo = CrearCatalogoValido();
        var nuevoCatalogo = CrearCatalogoValido();
        var tipoEquipamiento = CrearTipoEquipamientoValido();
        otroCatalogo.AgregarTipoEquipamiento(tipoEquipamiento);

        Assert.ThrowsExactly<DatosInvalidosExcepcion>(() => nuevoCatalogo.AgregarTipoEquipamiento(tipoEquipamiento));
    }

    [TestMethod]
    public void AgregarTipoEquipamiento_MismoTipoDosVeces_LanzaDatosInvalidosExcepcion()
    {
        var catalogo = CrearCatalogoValido();
        var tipoEquipamiento = CrearTipoEquipamientoValido();
        catalogo.AgregarTipoEquipamiento(tipoEquipamiento);

        Assert.ThrowsExactly<DatosInvalidosExcepcion>(() => catalogo.AgregarTipoEquipamiento(tipoEquipamiento));
    }

    [TestMethod]
    public void AgregarTipoEquipamiento_NombreRepetidoSinImportarMayusculas_LanzaDatosInvalidosExcepcion()
    {
        var catalogo = CrearCatalogoValido();
        var tipoEquipamiento = CrearTipoEquipamientoValido();
        var tipoConElMismoNombre = CrearTipoEquipamientoValido();
        tipoConElMismoNombre.Nombre = tipoEquipamiento.Nombre.ToUpperInvariant();
        catalogo.AgregarTipoEquipamiento(tipoEquipamiento);

        Assert.ThrowsExactly<DatosInvalidosExcepcion>(() => catalogo.AgregarTipoEquipamiento(tipoConElMismoNombre));
    }

    [TestMethod]
    public void AgregarTipoEquipamiento_CatalogoEliminado_LanzaCatalogoEliminadoExcepcion()
    {
        var catalogo = CrearCatalogoValido();
        catalogo.Eliminar();

        Assert.ThrowsExactly<CatalogoEliminadoExcepcion>(() => catalogo.AgregarTipoEquipamiento(CrearTipoEquipamientoValido()));
    }

    [TestMethod]
    public void RenombrarTipoEquipamiento_NombreLibre_CambiaElNombre()
    {
        var catalogo = CrearCatalogoValido();
        var tipoEquipamiento = CrearTipoEquipamientoValido();
        catalogo.AgregarTipoEquipamiento(tipoEquipamiento);

        catalogo.RenombrarTipoEquipamiento(tipoEquipamiento, OtroNombreTipo);

        Assert.AreEqual(OtroNombreTipo, tipoEquipamiento.Nombre);
    }

    [TestMethod]
    public void RenombrarTipoEquipamiento_NombreDeOtroTipo_LanzaDatosInvalidosExcepcion()
    {
        var catalogo = CrearCatalogoValido();
        var tipoEquipamiento = CrearTipoEquipamientoValido();
        var otroTipo = CrearTipoEquipamientoValido();
        otroTipo.Nombre = OtroNombreTipo;
        catalogo.AgregarTipoEquipamiento(tipoEquipamiento);
        catalogo.AgregarTipoEquipamiento(otroTipo);

        Assert.ThrowsExactly<DatosInvalidosExcepcion>(
            () => catalogo.RenombrarTipoEquipamiento(tipoEquipamiento, OtroNombreTipo));
    }

    [TestMethod]
    public void RenombrarTipoEquipamiento_SuMismoNombreConOtrasMayusculas_CambiaElNombre()
    {
        var catalogo = CrearCatalogoValido();
        var tipoEquipamiento = CrearTipoEquipamientoValido();
        catalogo.AgregarTipoEquipamiento(tipoEquipamiento);
        var mismoNombreEnMayusculas = tipoEquipamiento.Nombre.ToUpperInvariant();

        catalogo.RenombrarTipoEquipamiento(tipoEquipamiento, mismoNombreEnMayusculas);

        Assert.AreEqual(mismoNombreEnMayusculas, tipoEquipamiento.Nombre);
    }
}
