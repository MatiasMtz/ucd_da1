using UCD.Dominio.Excepciones;
using UCD.Dominio.Usuarios.Tipos;

namespace UCD.Dominio.Tests.Usuarios.Tipos;

[TestClass]
public class TipoUsuarioTest
{
    private const string DescripcionValida = "Personal docente que solicita equipamiento para sus clases";
    private const int MaxUnidadesValido = 10;
    private const int MaxPrestamosValido = 5;
    private const int BytesMaximosImagen = 200 * 1024;

    private readonly string imagenPng = Convert.ToBase64String([0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0x00]);
    private readonly string imagenJpeg = Convert.ToBase64String([0xFF, 0xD8, 0xFF, 0xE0, 0x00]);

    private TipoUsuario docente = null!;

    [TestInitialize]
    public void Inicializar()
    {
        docente = new Docente();
    }

    private string CrearPngDe(int cantidadDeBytes)
    {
        var bytes = new byte[cantidadDeBytes];
        byte[] firmaPng = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];
        firmaPng.CopyTo(bytes, 0);
        return Convert.ToBase64String(bytes);
    }

    [TestMethod]
    public void ActualizarDescripcion_DescripcionValida_GuardaLaDescripcion()
    {
        docente.ActualizarDescripcion(DescripcionValida);

        Assert.AreEqual(DescripcionValida, docente.Descripcion);
    }

    [TestMethod]
    public void ActualizarDescripcion_DescripcionNula_LanzaDescripcionTipoUsuarioInvalidaExcepcion()
    {
        Assert.ThrowsExactly<DescripcionTipoUsuarioInvalidaExcepcion>(() => docente.ActualizarDescripcion(null!));
    }

    [TestMethod]
    public void ActualizarDescripcion_DescripcionSoloEspacios_LanzaDescripcionTipoUsuarioInvalidaExcepcion()
    {
        Assert.ThrowsExactly<DescripcionTipoUsuarioInvalidaExcepcion>(() => docente.ActualizarDescripcion("   "));
    }

    [TestMethod]
    public void ActualizarDescripcion_DescripcionDe101Caracteres_LanzaDescripcionTipoUsuarioInvalidaExcepcion()
    {
        var descripcionLarga = new string('a', 101);

        Assert.ThrowsExactly<DescripcionTipoUsuarioInvalidaExcepcion>(() => docente.ActualizarDescripcion(descripcionLarga));
    }

    [TestMethod]
    public void ActualizarDescripcion_DescripcionDe100Caracteres_GuardaLaDescripcion()
    {
        var descripcionEnElLimite = new string('a', 100);

        docente.ActualizarDescripcion(descripcionEnElLimite);

        Assert.AreEqual(descripcionEnElLimite, docente.Descripcion);
    }

    [TestMethod]
    public void ActualizarTopes_DocenteConTopesValidos_GuardaElMaximoDeUnidades()
    {
        docente.ActualizarTopes(MaxUnidadesValido, MaxPrestamosValido);

        Assert.AreEqual(MaxUnidadesValido, docente.MaxUnidadesPorCatalogo);
    }

    [TestMethod]
    public void ActualizarTopes_DocenteConTopesValidos_GuardaElMaximoDePrestamos()
    {
        docente.ActualizarTopes(MaxUnidadesValido, MaxPrestamosValido);

        Assert.AreEqual(MaxPrestamosValido, docente.MaxPrestamosConcurrentes);
    }

    [TestMethod]
    public void ActualizarTopes_MaxUnidadesEnCero_LanzaTopeInvalidoExcepcion()
    {
        Assert.ThrowsExactly<TopeInvalidoExcepcion>(() => docente.ActualizarTopes(0, MaxPrestamosValido));
    }

    [TestMethod]
    public void ActualizarTopes_MaxUnidadesEn101_LanzaTopeInvalidoExcepcion()
    {
        Assert.ThrowsExactly<TopeInvalidoExcepcion>(() => docente.ActualizarTopes(101, MaxPrestamosValido));
    }

    [TestMethod]
    public void ActualizarTopes_MaxPrestamosEnCero_LanzaTopeInvalidoExcepcion()
    {
        Assert.ThrowsExactly<TopeInvalidoExcepcion>(() => docente.ActualizarTopes(MaxUnidadesValido, 0));
    }

    [TestMethod]
    public void ActualizarTopes_MaxPrestamosEn21_LanzaTopeInvalidoExcepcion()
    {
        Assert.ThrowsExactly<TopeInvalidoExcepcion>(() => docente.ActualizarTopes(MaxUnidadesValido, 21));
    }

    [TestMethod]
    public void ActualizarTopes_TopesEnElLimiteMaximo_GuardaElMaximoDePrestamos()
    {
        docente.ActualizarTopes(100, 20);

        Assert.AreEqual(20, docente.MaxPrestamosConcurrentes);
    }

    [TestMethod]
    public void ActualizarImagen_ImagenPng_GuardaLaImagen()
    {
        docente.ActualizarImagen(imagenPng);

        Assert.AreEqual(imagenPng, docente.Imagen);
    }

    [TestMethod]
    public void ActualizarImagen_ImagenJpeg_GuardaLaImagen()
    {
        docente.ActualizarImagen(imagenJpeg);

        Assert.AreEqual(imagenJpeg, docente.Imagen);
    }

    [TestMethod]
    public void ActualizarImagen_ImagenNula_LanzaImagenTipoUsuarioInvalidaExcepcion()
    {
        Assert.ThrowsExactly<ImagenTipoUsuarioInvalidaExcepcion>(() => docente.ActualizarImagen(null!));
    }

    [TestMethod]
    public void ActualizarImagen_TextoQueNoEsBase64_LanzaImagenTipoUsuarioInvalidaExcepcion()
    {
        Assert.ThrowsExactly<ImagenTipoUsuarioInvalidaExcepcion>(() => docente.ActualizarImagen("esto no es base64"));
    }

    [TestMethod]
    public void ActualizarImagen_ImagenGif_LanzaImagenTipoUsuarioInvalidaExcepcion()
    {
        var imagenGif = Convert.ToBase64String("GIF89a"u8.ToArray());

        Assert.ThrowsExactly<ImagenTipoUsuarioInvalidaExcepcion>(() => docente.ActualizarImagen(imagenGif));
    }

    [TestMethod]
    public void ActualizarImagen_ImagenDeMasDe200KB_LanzaImagenTipoUsuarioInvalidaExcepcion()
    {
        var imagenGrande = CrearPngDe(BytesMaximosImagen + 1);

        Assert.ThrowsExactly<ImagenTipoUsuarioInvalidaExcepcion>(() => docente.ActualizarImagen(imagenGrande));
    }

    [TestMethod]
    public void ActualizarTopes_TopesEnElLimiteMinimo_GuardaElMaximoDeUnidades()
    {
        docente.ActualizarTopes(1, 1);

        Assert.AreEqual(1, docente.MaxUnidadesPorCatalogo);
    }

    [TestMethod]
    public void ActualizarImagen_ImagenDe200KB_GuardaLaImagen()
    {
        var imagenEnElLimite = CrearPngDe(BytesMaximosImagen);

        docente.ActualizarImagen(imagenEnElLimite);

        Assert.AreEqual(imagenEnElLimite, docente.Imagen);
    }

    [TestMethod]
    public void PuedeConfigurarTopes_Docente_DevuelveVerdadero()
    {
        var puedeConfigurar = docente.PuedeConfigurarTopes();

        Assert.IsTrue(puedeConfigurar);
    }

    [TestMethod]
    public void PuedeConfigurarTopes_Estudiante_DevuelveVerdadero()
    {
        var estudiante = new Estudiante();

        var puedeConfigurar = estudiante.PuedeConfigurarTopes();

        Assert.IsTrue(puedeConfigurar);
    }

    [TestMethod]
    public void PuedeConfigurarTopes_Supervisor_DevuelveFalso()
    {
        var supervisor = new Supervisor();

        var puedeConfigurar = supervisor.PuedeConfigurarTopes();

        Assert.IsFalse(puedeConfigurar);
    }

    [TestMethod]
    public void PuedeConfigurarTopes_Administrador_DevuelveFalso()
    {
        var administrador = new Administrador();

        var puedeConfigurar = administrador.PuedeConfigurarTopes();

        Assert.IsFalse(puedeConfigurar);
    }

    [TestMethod]
    public void Nombre_Docente_EsDocente()
    {
        var nombre = docente.Nombre;

        Assert.AreEqual("Docente", nombre);
    }

    [TestMethod]
    public void Nombre_SinPermisos_EsSinPermisos()
    {
        var sinPermisos = new SinPermisos();

        var nombre = sinPermisos.Nombre;

        Assert.AreEqual("Sin permisos", nombre);
    }
}
