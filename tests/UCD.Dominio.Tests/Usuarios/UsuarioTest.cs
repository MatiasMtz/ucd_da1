using UCD.Dominio.Excepciones;
using UCD.Dominio.Usuarios;
using UCD.Dominio.Usuarios.Tipos;

namespace UCD.Dominio.Tests.Usuarios;

[TestClass]
public class UsuarioTest
{
    private const string DniValido = "12345672";
    private const string NombreValido = "Juan";
    private const string ApellidoValido = "Pérez";
    private const string EmailValido = "juan@ucd.edu.uy";
    private const string ContraseñaValida = "Clave1234";

    [TestMethod]
    public void Constructor_DatosValidos_AsignaDni()
    {
        var usuario = new Usuario(DniValido, NombreValido, ApellidoValido, EmailValido, ContraseñaValida);

        Assert.AreEqual(DniValido, usuario.Dni);
    }

    [TestMethod]
    public void Constructor_DatosValidos_AsignaNombre()
    {
        var usuario = new Usuario(DniValido, NombreValido, ApellidoValido, EmailValido, ContraseñaValida);

        Assert.AreEqual(NombreValido, usuario.Nombre);
    }

    [TestMethod]
    public void Constructor_DatosValidos_AsignaApellido()
    {
        var usuario = new Usuario(DniValido, NombreValido, ApellidoValido, EmailValido, ContraseñaValida);

        Assert.AreEqual(ApellidoValido, usuario.Apellido);
    }

    [TestMethod]
    public void Constructor_DatosValidos_AsignaEmail()
    {
        var usuario = new Usuario(DniValido, NombreValido, ApellidoValido, EmailValido, ContraseñaValida);

        Assert.AreEqual(EmailValido, usuario.Email);
    }

    [TestMethod]
    public void ContraseñaEsCorrecta_ContraseñaIgual_DevuelveTrue()
    {
        var usuario = new Usuario(DniValido, NombreValido, ApellidoValido, EmailValido, ContraseñaValida);

        var esCorrecta = usuario.ContraseñaEsCorrecta(ContraseñaValida);

        Assert.IsTrue(esCorrecta);
    }

    [TestMethod]
    public void ContraseñaEsCorrecta_ContraseñaDistinta_DevuelveFalse()
    {
        var usuario = new Usuario(DniValido, NombreValido, ApellidoValido, EmailValido, ContraseñaValida);

        var esCorrecta = usuario.ContraseñaEsCorrecta("OtraClave99");

        Assert.IsFalse(esCorrecta);
    }

    [TestMethod]
    public void Constructor_ContraseñaMenorA8Caracteres_LanzaContraseñaInvalidaExcepcion()
    {
        var contraseñaDe7Caracteres = "Clave12";

        Assert.ThrowsExactly<ContraseñaInvalidaExcepcion>(
            () => new Usuario(DniValido, NombreValido, ApellidoValido, EmailValido, contraseñaDe7Caracteres));
    }

    [TestMethod]
    public void Constructor_ContraseñaSinMayuscula_LanzaContraseñaInvalidaExcepcion()
    {
        var contraseñaSinMayuscula = "clave1234";

        Assert.ThrowsExactly<ContraseñaInvalidaExcepcion>(
            () => new Usuario(DniValido, NombreValido, ApellidoValido, EmailValido, contraseñaSinMayuscula));
    }

    [TestMethod]
    public void Constructor_ContraseñaSinMinuscula_LanzaContraseñaInvalidaExcepcion()
    {
        var contraseñaSinMinuscula = "CLAVE1234";

        Assert.ThrowsExactly<ContraseñaInvalidaExcepcion>(
            () => new Usuario(DniValido, NombreValido, ApellidoValido, EmailValido, contraseñaSinMinuscula));
    }

    [TestMethod]
    public void Constructor_ContraseñaSinDigito_LanzaContraseñaInvalidaExcepcion()
    {
        var contraseñaSinDigito = "ClaveSegura";

        Assert.ThrowsExactly<ContraseñaInvalidaExcepcion>(
            () => new Usuario(DniValido, NombreValido, ApellidoValido, EmailValido, contraseñaSinDigito));
    }

    [TestMethod]
    public void Constructor_DniConDigitoVerificadorIncorrecto_LanzaDniInvalidoExcepcion()
    {
        var dniConDigitoVerificadorIncorrecto = "12345678";

        Assert.ThrowsExactly<DniInvalidoExcepcion>(
            () => new Usuario(dniConDigitoVerificadorIncorrecto, NombreValido, ApellidoValido, EmailValido, ContraseñaValida));
    }

    [TestMethod]
    public void Constructor_DniConLetras_LanzaDniInvalidoExcepcion()
    {
        var dniConLetras = "A2345676";

        Assert.ThrowsExactly<DniInvalidoExcepcion>(
            () => new Usuario(dniConLetras, NombreValido, ApellidoValido, EmailValido, ContraseñaValida));
    }

    [TestMethod]
    public void Constructor_DniConMasDe8Digitos_LanzaDniInvalidoExcepcion()
    {
        var dniDe9Digitos = "123456722";

        Assert.ThrowsExactly<DniInvalidoExcepcion>(
            () => new Usuario(dniDe9Digitos, NombreValido, ApellidoValido, EmailValido, ContraseñaValida));
    }

    [TestMethod]
    public void Constructor_DniValidoDe7Digitos_AsignaDni()
    {
        var dniValidoDe7Digitos = "2345674";

        var usuario = new Usuario(dniValidoDe7Digitos, NombreValido, ApellidoValido, EmailValido, ContraseñaValida);

        Assert.AreEqual(dniValidoDe7Digitos, usuario.Dni);
    }

    [TestMethod]
    public void Constructor_DniConMenosDe7Digitos_LanzaDniInvalidoExcepcion()
    {
        var dniDe6Digitos = "234560";

        Assert.ThrowsExactly<DniInvalidoExcepcion>(
            () => new Usuario(dniDe6Digitos, NombreValido, ApellidoValido, EmailValido, ContraseñaValida));
    }

    [TestMethod]
    public void Constructor_NombreConMenosDe2Caracteres_LanzaNombreInvalidoExcepcion()
    {
        var nombreDe1Caracter = "J";

        Assert.ThrowsExactly<NombreInvalidoExcepcion>(
            () => new Usuario(DniValido, nombreDe1Caracter, ApellidoValido, EmailValido, ContraseñaValida));
    }

    [TestMethod]
    public void Constructor_NombreConMasDe50Caracteres_LanzaNombreInvalidoExcepcion()
    {
        var nombreDe51Caracteres = new string('a', 51);

        Assert.ThrowsExactly<NombreInvalidoExcepcion>(
            () => new Usuario(DniValido, nombreDe51Caracteres, ApellidoValido, EmailValido, ContraseñaValida));
    }

    [TestMethod]
    public void Constructor_ApellidoConMenosDe2Caracteres_LanzaApellidoInvalidoExcepcion()
    {
        var apellidoDe1Caracter = "P";

        Assert.ThrowsExactly<ApellidoInvalidoExcepcion>(
            () => new Usuario(DniValido, NombreValido, apellidoDe1Caracter, EmailValido, ContraseñaValida));
    }

    [TestMethod]
    public void Constructor_ApellidoConMasDe50Caracteres_LanzaApellidoInvalidoExcepcion()
    {
        var apellidoDe51Caracteres = new string('a', 51);

        Assert.ThrowsExactly<ApellidoInvalidoExcepcion>(
            () => new Usuario(DniValido, NombreValido, apellidoDe51Caracteres, EmailValido, ContraseñaValida));
    }

    [TestMethod]
    public void Constructor_EmailSinArroba_LanzaEmailInvalidoExcepcion()
    {
        var emailSinArroba = "juanucd.edu.uy";

        Assert.ThrowsExactly<EmailInvalidoExcepcion>(
            () => new Usuario(DniValido, NombreValido, ApellidoValido, emailSinArroba, ContraseñaValida));
    }

    [TestMethod]
    public void Constructor_EmailConMasDeUnArroba_LanzaEmailInvalidoExcepcion()
    {
        var emailConDosArrobas = "juan@@ucd.edu.uy";

        Assert.ThrowsExactly<EmailInvalidoExcepcion>(
            () => new Usuario(DniValido, NombreValido, ApellidoValido, emailConDosArrobas, ContraseñaValida));
    }

    [TestMethod]
    public void Constructor_EmailSinTextoAntesDelArroba_LanzaEmailInvalidoExcepcion()
    {
        var emailSinTextoAntesDelArroba = "@ucd.edu.uy";

        Assert.ThrowsExactly<EmailInvalidoExcepcion>(
            () => new Usuario(DniValido, NombreValido, ApellidoValido, emailSinTextoAntesDelArroba, ContraseñaValida));
    }

    [TestMethod]
    public void Constructor_EmailSinPuntoDespuesDelArroba_LanzaEmailInvalidoExcepcion()
    {
        var emailSinPuntoDespuesDelArroba = "juan@ucd";

        Assert.ThrowsExactly<EmailInvalidoExcepcion>(
            () => new Usuario(DniValido, NombreValido, ApellidoValido, emailSinPuntoDespuesDelArroba, ContraseñaValida));
    }

    [TestMethod]
    public void Constructor_EmailNulo_LanzaEmailInvalidoExcepcion()
    {
        string emailNulo = null!;

        Assert.ThrowsExactly<EmailInvalidoExcepcion>(
            () => new Usuario(DniValido, NombreValido, ApellidoValido, emailNulo, ContraseñaValida));
    }

    [TestMethod]
    public void Constructor_DniNulo_LanzaDniInvalidoExcepcion()
    {
        string dniNulo = null!;

        Assert.ThrowsExactly<DniInvalidoExcepcion>(
            () => new Usuario(dniNulo, NombreValido, ApellidoValido, EmailValido, ContraseñaValida));
    }

    [TestMethod]
    public void Constructor_NombreNulo_LanzaNombreInvalidoExcepcion()
    {
        string nombreNulo = null!;

        Assert.ThrowsExactly<NombreInvalidoExcepcion>(
            () => new Usuario(DniValido, nombreNulo, ApellidoValido, EmailValido, ContraseñaValida));
    }

    [TestMethod]
    public void Constructor_ApellidoNulo_LanzaApellidoInvalidoExcepcion()
    {
        string apellidoNulo = null!;

        Assert.ThrowsExactly<ApellidoInvalidoExcepcion>(
            () => new Usuario(DniValido, NombreValido, apellidoNulo, EmailValido, ContraseñaValida));
    }

    [TestMethod]
    public void Constructor_ContraseñaNula_LanzaContraseñaInvalidaExcepcion()
    {
        string contraseñaNula = null!;

        Assert.ThrowsExactly<ContraseñaInvalidaExcepcion>(
            () => new Usuario(DniValido, NombreValido, ApellidoValido, EmailValido, contraseñaNula));
    }

    [TestMethod]
    public void Constructor_DatosValidos_UsuarioQuedaActivo()
    {
        var usuario = new Usuario(DniValido, NombreValido, ApellidoValido, EmailValido, ContraseñaValida);

        Assert.IsTrue(usuario.Activo);
    }

    [TestMethod]
    public void Desactivar_UsuarioActivo_QuedaInactivo()
    {
        var usuario = new Usuario(DniValido, NombreValido, ApellidoValido, EmailValido, ContraseñaValida);

        usuario.Desactivar();

        Assert.IsFalse(usuario.Activo);
    }

    [TestMethod]
    public void Activar_UsuarioInactivo_QuedaActivo()
    {
        var usuario = new Usuario(DniValido, NombreValido, ApellidoValido, EmailValido, ContraseñaValida);
        usuario.Desactivar();

        usuario.Activar();

        Assert.IsTrue(usuario.Activo);
    }

    [TestMethod]
    public void Constructor_DatosValidos_TipoEsSinPermisos()
    {
        var usuario = new Usuario(DniValido, NombreValido, ApellidoValido, EmailValido, ContraseñaValida);

        Assert.IsInstanceOfType<SinPermisos>(usuario.Tipo);
    }

    [TestMethod]
    public void CambiarTipo_TipoDocente_TipoEsDocente()
    {
        var usuario = new Usuario(DniValido, NombreValido, ApellidoValido, EmailValido, ContraseñaValida);

        usuario.CambiarTipo(new Docente());

        Assert.IsInstanceOfType<Docente>(usuario.Tipo);
    }

    [TestMethod]
    public void CambiarTipo_TipoNulo_LanzaTipoUsuarioInvalidoExcepcion()
    {
        var usuario = new Usuario(DniValido, NombreValido, ApellidoValido, EmailValido, ContraseñaValida);
        TipoUsuario tipoNulo = null!;

        Assert.ThrowsExactly<TipoUsuarioInvalidoExcepcion>(() => usuario.CambiarTipo(tipoNulo));
    }

    [TestMethod]
    public void Constructor_DatosValidos_NoDebeCambiarContraseña()
    {
        var usuario = new Usuario(DniValido, NombreValido, ApellidoValido, EmailValido, ContraseñaValida);

        Assert.IsFalse(usuario.DebeCambiarContraseña);
    }

    [TestMethod]
    public void ExigirCambioDeContraseña_UsuarioNuevo_DebeCambiarContraseña()
    {
        var usuario = new Usuario(DniValido, NombreValido, ApellidoValido, EmailValido, ContraseñaValida);

        usuario.ExigirCambioDeContraseña();

        Assert.IsTrue(usuario.DebeCambiarContraseña);
    }

    [TestMethod]
    public void CambiarContraseña_ContraseñaActualCorrecta_NuevaContraseñaEsCorrecta()
    {
        var usuario = new Usuario(DniValido, NombreValido, ApellidoValido, EmailValido, ContraseñaValida);
        var nuevaContraseña = "NuevaClave99";

        usuario.CambiarContraseña(ContraseñaValida, nuevaContraseña);

        Assert.IsTrue(usuario.ContraseñaEsCorrecta(nuevaContraseña));
    }

    [TestMethod]
    public void CambiarContraseña_ContraseñaActualIncorrecta_LanzaContraseñaIncorrectaExcepcion()
    {
        var usuario = new Usuario(DniValido, NombreValido, ApellidoValido, EmailValido, ContraseñaValida);

        Assert.ThrowsExactly<ContraseñaIncorrectaExcepcion>(
            () => usuario.CambiarContraseña("OtraClave99", "NuevaClave99"));
    }

    [TestMethod]
    public void CambiarContraseña_NuevaContraseñaSinDigito_LanzaContraseñaInvalidaExcepcion()
    {
        var usuario = new Usuario(DniValido, NombreValido, ApellidoValido, EmailValido, ContraseñaValida);

        Assert.ThrowsExactly<ContraseñaInvalidaExcepcion>(
            () => usuario.CambiarContraseña(ContraseñaValida, "ClaveNueva"));
    }

    [TestMethod]
    public void CambiarContraseña_UsuarioObligadoACambiarla_YaNoDebeCambiarContraseña()
    {
        var usuario = new Usuario(DniValido, NombreValido, ApellidoValido, EmailValido, ContraseñaValida);
        usuario.ExigirCambioDeContraseña();

        usuario.CambiarContraseña(ContraseñaValida, "NuevaClave99");

        Assert.IsFalse(usuario.DebeCambiarContraseña);
    }

    [TestMethod]
    public void TienePermiso_DocenteActivoConPermiso_DevuelveTrue()
    {
        var usuario = new Usuario(DniValido, NombreValido, ApellidoValido, EmailValido, ContraseñaValida);
        usuario.CambiarTipo(new Docente());

        var tienePermiso = usuario.TienePermiso(Permiso.SolicitarPrestamo);

        Assert.IsTrue(tienePermiso);
    }

    [TestMethod]
    public void TienePermiso_DocenteDesactivado_DevuelveFalse()
    {
        var usuario = new Usuario(DniValido, NombreValido, ApellidoValido, EmailValido, ContraseñaValida);
        usuario.CambiarTipo(new Docente());
        usuario.Desactivar();

        var tienePermiso = usuario.TienePermiso(Permiso.SolicitarPrestamo);

        Assert.IsFalse(tienePermiso);
    }

    [TestMethod]
    public void TienePermiso_UsuarioSinPermisos_DevuelveFalse()
    {
        var usuario = new Usuario(DniValido, NombreValido, ApellidoValido, EmailValido, ContraseñaValida);

        var tienePermiso = usuario.TienePermiso(Permiso.SolicitarPrestamo);

        Assert.IsFalse(tienePermiso);
    }

    [TestMethod]
    public void PuedeSolicitarUnidades_DocenteCantidadIgualAlMaximo_DevuelveTrue()
    {
        var usuario = new Usuario(DniValido, NombreValido, ApellidoValido, EmailValido, ContraseñaValida);
        usuario.CambiarTipo(new Docente());

        var puedeSolicitar = usuario.PuedeSolicitarUnidades(40);

        Assert.IsTrue(puedeSolicitar);
    }

    [TestMethod]
    public void PuedeSolicitarUnidades_DocenteCantidadMayorAlMaximo_DevuelveFalse()
    {
        var usuario = new Usuario(DniValido, NombreValido, ApellidoValido, EmailValido, ContraseñaValida);
        usuario.CambiarTipo(new Docente());

        var puedeSolicitar = usuario.PuedeSolicitarUnidades(41);

        Assert.IsFalse(puedeSolicitar);
    }

    [TestMethod]
    public void PuedeTenerOtroPrestamo_DocenteConMenosPrestamosQueElMaximo_DevuelveTrue()
    {
        var usuario = new Usuario(DniValido, NombreValido, ApellidoValido, EmailValido, ContraseñaValida);
        usuario.CambiarTipo(new Docente());

        var puedeTenerOtro = usuario.PuedeTenerOtroPrestamo(2);

        Assert.IsTrue(puedeTenerOtro);
    }

    [TestMethod]
    public void PuedeTenerOtroPrestamo_DocenteConPrestamosIgualAlMaximo_DevuelveFalse()
    {
        var usuario = new Usuario(DniValido, NombreValido, ApellidoValido, EmailValido, ContraseñaValida);
        usuario.CambiarTipo(new Docente());

        var puedeTenerOtro = usuario.PuedeTenerOtroPrestamo(3);

        Assert.IsFalse(puedeTenerOtro);
    }

    [TestMethod]
    public void ActualizarNombre_NombreValido_AsignaNombre()
    {
        var usuario = new Usuario(DniValido, NombreValido, ApellidoValido, EmailValido, ContraseñaValida);
        var nuevoNombre = "Pedro";

        usuario.ActualizarNombre(nuevoNombre);

        Assert.AreEqual(nuevoNombre, usuario.Nombre);
    }

    [TestMethod]
    public void ActualizarNombre_NombreDeUnCaracter_LanzaNombreInvalidoExcepcion()
    {
        var usuario = new Usuario(DniValido, NombreValido, ApellidoValido, EmailValido, ContraseñaValida);

        Assert.ThrowsExactly<NombreInvalidoExcepcion>(() => usuario.ActualizarNombre("P"));
    }

    [TestMethod]
    public void ActualizarApellido_ApellidoValido_AsignaApellido()
    {
        var usuario = new Usuario(DniValido, NombreValido, ApellidoValido, EmailValido, ContraseñaValida);
        var nuevoApellido = "González";

        usuario.ActualizarApellido(nuevoApellido);

        Assert.AreEqual(nuevoApellido, usuario.Apellido);
    }

    [TestMethod]
    public void ActualizarApellido_ApellidoDeUnCaracter_LanzaApellidoInvalidoExcepcion()
    {
        var usuario = new Usuario(DniValido, NombreValido, ApellidoValido, EmailValido, ContraseñaValida);

        Assert.ThrowsExactly<ApellidoInvalidoExcepcion>(() => usuario.ActualizarApellido("G"));
    }

    [TestMethod]
    public void ActualizarEmail_EmailValido_AsignaEmail()
    {
        var usuario = new Usuario(DniValido, NombreValido, ApellidoValido, EmailValido, ContraseñaValida);
        var nuevoEmail = "juan.perez@ucd.edu.uy";

        usuario.ActualizarEmail(nuevoEmail);

        Assert.AreEqual(nuevoEmail, usuario.Email);
    }

    [TestMethod]
    public void ActualizarEmail_EmailSinArroba_LanzaEmailInvalidoExcepcion()
    {
        var usuario = new Usuario(DniValido, NombreValido, ApellidoValido, EmailValido, ContraseñaValida);

        Assert.ThrowsExactly<EmailInvalidoExcepcion>(() => usuario.ActualizarEmail("juanucd.edu.uy"));
    }

    [TestMethod]
    public void ActualizarNombre_NombreInvalido_ConservaNombreAnterior()
    {
        var usuario = new Usuario(DniValido, NombreValido, ApellidoValido, EmailValido, ContraseñaValida);

        try
        {
            usuario.ActualizarNombre("P");
        }
        catch (NombreInvalidoExcepcion)
        {
        }

        Assert.AreEqual(NombreValido, usuario.Nombre);
    }

    [TestMethod]
    public void ActualizarApellido_ApellidoInvalido_ConservaApellidoAnterior()
    {
        var usuario = new Usuario(DniValido, NombreValido, ApellidoValido, EmailValido, ContraseñaValida);

        try
        {
            usuario.ActualizarApellido("G");
        }
        catch (ApellidoInvalidoExcepcion)
        {
        }

        Assert.AreEqual(ApellidoValido, usuario.Apellido);
    }

    [TestMethod]
    public void ActualizarEmail_EmailInvalido_ConservaEmailAnterior()
    {
        var usuario = new Usuario(DniValido, NombreValido, ApellidoValido, EmailValido, ContraseñaValida);

        try
        {
            usuario.ActualizarEmail("juanucd.edu.uy");
        }
        catch (EmailInvalidoExcepcion)
        {
        }

        Assert.AreEqual(EmailValido, usuario.Email);
    }
}
