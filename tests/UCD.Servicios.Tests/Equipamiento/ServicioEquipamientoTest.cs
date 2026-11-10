using UCD.Dominio.Excepciones;
using UCD.Dominio.Equipamiento;
using UCD.Dominio.Usuarios;
using UCD.Dominio.Usuarios.Tipos;
using UCD.Servicios.Equipamiento;
using UCD.Servicios.Excepciones;
using UCD.Servicios.Tests.Fakes;

namespace UCD.Servicios.Tests.Equipamiento;

[TestClass]
public class ServicioEquipamientoTest
{
    private const string DniValido = "12345672";
    private const string NombreValido = "Juan";
    private const string ApellidoValido = "Pérez";
    private const string EmailValido = "juan@ucd.edu.uy";
    private const string ContrasenaValida = "Clave1234";
    private const string NombreCatalogo = "Equipamiento UCD";
    private const string NombreCatalogoEnMayusculas = "EQUIPAMIENTO UCD";
    private const string NombreCatalogoNuevo = "Catálogo Campus Pocitos";
    private const string NombreTipo = "Notebook Lenovo ThinkPad T14";
    private const string OtroNombreTipo = "Proyector Epson PowerLite";
    private const string DescripcionTipo = "Notebook para uso académico";
    private const int DuracionValida = 5;
    private const string IdentificacionValida = "NTB-0001";
    private const string OtraIdentificacion = "NTB-0002";
    private const string UbicacionValida = "Depósito Central";
    private const string OtraUbicacion = "Laboratorio 3";
    private const string NumeroSerieValido = "PF3A7X21";
    private const string TextoBuscado = "lenovo";

    private Catalogo catalogo = null!;
    private RepositorioCatalogoFake repositorioCatalogo = null!;
    private ServicioEquipamiento servicioEquipamiento = null!;

    [TestInitialize]
    public void Inicializar()
    {
        catalogo = new Catalogo { Nombre = NombreCatalogo };
        repositorioCatalogo = new RepositorioCatalogoFake();
        repositorioCatalogo.Guardar(catalogo);
        repositorioCatalogo.Agregar(catalogo);
        servicioEquipamiento = new ServicioEquipamiento(repositorioCatalogo);
    }

    private Usuario CrearUsuarioDeTipo(TipoUsuario tipo)
    {
        var usuario = new Usuario(DniValido, NombreValido, ApellidoValido, EmailValido, ContrasenaValida);
        usuario.CambiarTipo(tipo);
        return usuario;
    }

    private TipoEquipamiento RegistrarTipoComoSupervisor(string nombre)
    {
        return servicioEquipamiento.RegistrarTipo(CrearUsuarioDeTipo(new Supervisor()), catalogo, nombre,
            DescripcionTipo, DuracionValida, false, Categoria.Computacion);
    }
    private UnidadFisica RegistrarUnidadComoFuncionario(TipoEquipamiento tipo, string identificacion,
        string? numeroSerie)
    {
        return servicioEquipamiento.RegistrarUnidad(CrearUsuarioDeTipo(new FuncionarioCentroEquipamiento()), catalogo,
            tipo, identificacion, UbicacionValida, numeroSerie);
    }

    private void AgregarOtroCatalogoConUnidad(string identificacion, string? numeroSerie)
    {
        var otroCatalogo = new Catalogo { Nombre = NombreCatalogoNuevo };
        var tipo = new TipoEquipamiento
        {
            Nombre = OtroNombreTipo,
            DuracionMaximaDias = DuracionValida,
            Categoria = Categoria.Computacion
        };
        otroCatalogo.AgregarTipoEquipamiento(tipo);
        tipo.AgregarUnidadFisica(new UnidadFisica(identificacion, UbicacionValida, numeroSerie));
        repositorioCatalogo.Agregar(otroCatalogo);
    }
    private TipoEquipamiento AgregarTipoAlCatalogo(string nombre)
    {
        var tipo = new TipoEquipamiento
        {
            Nombre = nombre,
            Descripcion = DescripcionTipo,
            DuracionMaximaDias = DuracionValida,
            Categoria = Categoria.Computacion
        };
        catalogo.AgregarTipoEquipamiento(tipo);
        return tipo;
    }

    [TestMethod]
    public void Constructor_RepositorioNulo_LanzaRepositorioNuloExcepcion()
    {
        IRepositorioCatalogo repositorioNulo = null!;

        Assert.ThrowsExactly<RepositorioNuloExcepcion>(() => new ServicioEquipamiento(repositorioNulo));
    }

    [TestMethod]
    public void CambiarNombreCatalogo_Supervisor_CambiaElNombre()
    {
        servicioEquipamiento.CambiarNombreCatalogo(CrearUsuarioDeTipo(new Supervisor()), catalogo, NombreCatalogoNuevo);

        Assert.AreEqual(NombreCatalogoNuevo, catalogo.Nombre);
    }

    [TestMethod]
    public void CambiarNombreCatalogo_Supervisor_GuardaElCatalogo()
    {
        servicioEquipamiento.CambiarNombreCatalogo(CrearUsuarioDeTipo(new Supervisor()), catalogo, NombreCatalogoNuevo);

        Assert.Contains(catalogo, repositorioCatalogo.CatalogosActualizados);
    }

    [TestMethod]
    public void CambiarNombreCatalogo_Docente_LanzaUsuarioNoAutorizadoExcepcion()
    {
        var docente = CrearUsuarioDeTipo(new Docente());

        Assert.ThrowsExactly<UsuarioNoAutorizadoExcepcion>(
            () => servicioEquipamiento.CambiarNombreCatalogo(docente, catalogo, NombreCatalogoNuevo));
    }

    [TestMethod]
    public void CambiarNombreCatalogo_NombreDeOtroCatalogo_LanzaNombreCatalogoDuplicadoExcepcion()
    {
        repositorioCatalogo.Agregar(new Catalogo { Nombre = NombreCatalogoNuevo });

        Assert.ThrowsExactly<NombreCatalogoDuplicadoExcepcion>(() => servicioEquipamiento.CambiarNombreCatalogo(
            CrearUsuarioDeTipo(new Supervisor()), catalogo, NombreCatalogoNuevo));
    }

    [TestMethod]
    public void CambiarNombreCatalogo_MismoNombreConOtrasMayusculas_CambiaElNombre()
    {
        servicioEquipamiento.CambiarNombreCatalogo(CrearUsuarioDeTipo(new Supervisor()), catalogo,
            NombreCatalogoEnMayusculas);

        Assert.AreEqual(NombreCatalogoEnMayusculas, catalogo.Nombre);
    }

    [TestMethod]
    public void RegistrarTipo_Supervisor_LoAgregaAlCatalogo()
    {
        var tipo = RegistrarTipoComoSupervisor(NombreTipo);

        Assert.Contains(tipo, catalogo.TiposEquipamiento);
    }

    [TestMethod]
    public void RegistrarTipo_Supervisor_GuardaElCatalogo()
    {
        RegistrarTipoComoSupervisor(NombreTipo);

        Assert.Contains(catalogo, repositorioCatalogo.CatalogosActualizados);
    }

    [TestMethod]
    public void RegistrarTipo_Funcionario_LanzaUsuarioNoAutorizadoExcepcion()
    {
        var funcionario = CrearUsuarioDeTipo(new FuncionarioCentroEquipamiento());

        Assert.ThrowsExactly<UsuarioNoAutorizadoExcepcion>(() => servicioEquipamiento.RegistrarTipo(funcionario,
            catalogo, NombreTipo, DescripcionTipo, DuracionValida, false, Categoria.Computacion));
    }

    [TestMethod]
    public void RegistrarTipo_NombreRepetido_LanzaDatosInvalidosExcepcion()
    {
        RegistrarTipoComoSupervisor(NombreTipo);

        Assert.ThrowsExactly<DatosInvalidosExcepcion>(() => RegistrarTipoComoSupervisor(NombreTipo));
    }

    [TestMethod]
    public void ModificarTipo_Supervisor_ActualizaLaCategoria()
    {
        var tipo = RegistrarTipoComoSupervisor(NombreTipo);

        servicioEquipamiento.ModificarTipo(CrearUsuarioDeTipo(new Supervisor()), catalogo, tipo, NombreTipo,
            DescripcionTipo, DuracionValida, true, Categoria.Audiovisual);

        Assert.AreEqual(Categoria.Audiovisual, tipo.Categoria);
    }

    [TestMethod]
    public void ModificarTipo_Supervisor_GuardaElCatalogo()
    {
        var tipo = AgregarTipoAlCatalogo(NombreTipo);

        servicioEquipamiento.ModificarTipo(CrearUsuarioDeTipo(new Supervisor()), catalogo, tipo, NombreTipo,
            DescripcionTipo, DuracionValida, true, Categoria.Audiovisual);

        Assert.Contains(catalogo, repositorioCatalogo.CatalogosActualizados);
    }

    [TestMethod]
    public void ModificarTipo_NombreDeOtroTipo_LanzaDatosInvalidosExcepcion()
    {
        RegistrarTipoComoSupervisor(OtroNombreTipo);
        var tipo = RegistrarTipoComoSupervisor(NombreTipo);

        Assert.ThrowsExactly<DatosInvalidosExcepcion>(() => servicioEquipamiento.ModificarTipo(
            CrearUsuarioDeTipo(new Supervisor()), catalogo, tipo, OtroNombreTipo, DescripcionTipo, DuracionValida,
            false, Categoria.Computacion));
    }

    [TestMethod]
    public void Discontinuar_Supervisor_ElTipoQuedaDiscontinuado()
    {
        var tipo = RegistrarTipoComoSupervisor(NombreTipo);

        servicioEquipamiento.Discontinuar(CrearUsuarioDeTipo(new Supervisor()), tipo);

        Assert.IsFalse(tipo.EstaActivo());
    }

    [TestMethod]
    public void Reactivar_TipoDiscontinuado_QuedaActivo()
    {
        var supervisor = CrearUsuarioDeTipo(new Supervisor());
        var tipo = RegistrarTipoComoSupervisor(NombreTipo);
        servicioEquipamiento.Discontinuar(supervisor, tipo);

        servicioEquipamiento.Reactivar(supervisor, tipo);

        Assert.IsTrue(tipo.EstaActivo());
    }

    [TestMethod]
    public void BuscarTipos_PorParteDelNombre_DevuelveLosQueCoinciden()
    {
        RegistrarTipoComoSupervisor(NombreTipo);
        RegistrarTipoComoSupervisor(OtroNombreTipo);

        IReadOnlyList<TipoEquipamiento> encontrados =
            servicioEquipamiento.BuscarTipos(CrearUsuarioDeTipo(new Supervisor()), catalogo, TextoBuscado, null);

        Assert.HasCount(1, encontrados);
    }

    [TestMethod]
    public void RegistrarUnidad_Funcionario_LaAgregaAlTipo()
    {
        var tipo = RegistrarTipoComoSupervisor(NombreTipo);

        var unidad = RegistrarUnidadComoFuncionario(tipo, IdentificacionValida, NumeroSerieValido);

        Assert.Contains(unidad, tipo.UnidadesFisicas);
    }

    [TestMethod]
    public void RegistrarUnidad_Docente_LanzaUsuarioNoAutorizadoExcepcion()
    {
        var tipo = RegistrarTipoComoSupervisor(NombreTipo);
        var docente = CrearUsuarioDeTipo(new Docente());

        Assert.ThrowsExactly<UsuarioNoAutorizadoExcepcion>(() => servicioEquipamiento.RegistrarUnidad(docente,
            catalogo, tipo, IdentificacionValida, UbicacionValida, null));
    }

    [TestMethod]
    public void RegistrarUnidad_IdentificacionRepetidaEnOtroTipo_LanzaIdentificacionDuplicadaExcepcion()
    {
        var tipo = RegistrarTipoComoSupervisor(NombreTipo);
        var otroTipo = RegistrarTipoComoSupervisor(OtroNombreTipo);
        RegistrarUnidadComoFuncionario(tipo, IdentificacionValida, null);

        Assert.ThrowsExactly<IdentificacionDuplicadaExcepcion>(
            () => RegistrarUnidadComoFuncionario(otroTipo, IdentificacionValida, null));
    }

    [TestMethod]
    public void RegistrarUnidad_NumeroSerieRepetido_LanzaNumeroSerieDuplicadoExcepcion()
    {
        var tipo = RegistrarTipoComoSupervisor(NombreTipo);
        RegistrarUnidadComoFuncionario(tipo, IdentificacionValida, NumeroSerieValido);

        Assert.ThrowsExactly<NumeroSerieDuplicadoExcepcion>(
            () => RegistrarUnidadComoFuncionario(tipo, OtraIdentificacion, NumeroSerieValido));
    }

    [TestMethod]
    public void RegistrarUnidad_DosUnidadesSinNumeroSerie_RegistraAmbas()
    {
        var tipo = RegistrarTipoComoSupervisor(NombreTipo);
        RegistrarUnidadComoFuncionario(tipo, IdentificacionValida, null);

        RegistrarUnidadComoFuncionario(tipo, OtraIdentificacion, null);

        Assert.HasCount(2, tipo.UnidadesFisicas);
    }

    [TestMethod]
    public void RegistrarUnidad_Funcionario_GuardaElCatalogo()
    {
        var tipo = AgregarTipoAlCatalogo(NombreTipo);

        RegistrarUnidadComoFuncionario(tipo, IdentificacionValida, null);

        Assert.Contains(catalogo, repositorioCatalogo.CatalogosActualizados);
    }

    [TestMethod]
    public void RegistrarUnidad_IdentificacionUsadaEnOtroCatalogo_LanzaIdentificacionDuplicadaExcepcion()
    {
        var tipo = AgregarTipoAlCatalogo(NombreTipo);
        AgregarOtroCatalogoConUnidad(IdentificacionValida, null);

        Assert.ThrowsExactly<IdentificacionDuplicadaExcepcion>(
            () => RegistrarUnidadComoFuncionario(tipo, IdentificacionValida, null));
    }

    [TestMethod]
    public void RegistrarUnidad_NumeroSerieUsadoEnOtroCatalogo_LanzaNumeroSerieDuplicadoExcepcion()
    {
        var tipo = AgregarTipoAlCatalogo(NombreTipo);
        AgregarOtroCatalogoConUnidad(OtraIdentificacion, NumeroSerieValido);

        Assert.ThrowsExactly<NumeroSerieDuplicadoExcepcion>(
            () => RegistrarUnidadComoFuncionario(tipo, IdentificacionValida, NumeroSerieValido));
    }

    [TestMethod]
    public void ModificarUnidad_NumeroSerieDeOtraUnidad_LanzaNumeroSerieDuplicadoExcepcion()
    {
        var tipo = RegistrarTipoComoSupervisor(NombreTipo);
        RegistrarUnidadComoFuncionario(tipo, IdentificacionValida, NumeroSerieValido);
        var unidad = RegistrarUnidadComoFuncionario(tipo, OtraIdentificacion, null);

        Assert.ThrowsExactly<NumeroSerieDuplicadoExcepcion>(() => servicioEquipamiento.ModificarUnidad(
            CrearUsuarioDeTipo(new FuncionarioCentroEquipamiento()), catalogo, unidad, UbicacionValida,
            NumeroSerieValido, null));
    }

    [TestMethod]
    public void EnviarAMantenimiento_Funcionario_LaUnidadQuedaEnMantenimiento()
    {
        var tipo = RegistrarTipoComoSupervisor(NombreTipo);
        var unidad = RegistrarUnidadComoFuncionario(tipo, IdentificacionValida, null);

        servicioEquipamiento.EnviarAMantenimiento(CrearUsuarioDeTipo(new FuncionarioCentroEquipamiento()), unidad);

        Assert.AreEqual(EstadoUnidadFisica.EnMantenimiento, unidad.Estado);
    }

    [TestMethod]
    public void DarDeBaja_Supervisor_LaUnidadQuedaDadaDeBaja()
    {
        var tipo = RegistrarTipoComoSupervisor(NombreTipo);
        var unidad = RegistrarUnidadComoFuncionario(tipo, IdentificacionValida, null);

        servicioEquipamiento.DarDeBaja(CrearUsuarioDeTipo(new Supervisor()), unidad);

        Assert.AreEqual(EstadoUnidadFisica.DadaDeBaja, unidad.Estado);
    }

    [TestMethod]
    public void MarcarDisponible_UnidadEnMantenimiento_QuedaDisponible()
    {
        var funcionario = CrearUsuarioDeTipo(new FuncionarioCentroEquipamiento());
        var tipo = RegistrarTipoComoSupervisor(NombreTipo);
        var unidad = RegistrarUnidadComoFuncionario(tipo, IdentificacionValida, null);
        servicioEquipamiento.EnviarAMantenimiento(funcionario, unidad);

        servicioEquipamiento.MarcarDisponible(funcionario, unidad);

        Assert.AreEqual(EstadoUnidadFisica.Disponible, unidad.Estado);
    }

    [TestMethod]
    public void ObtenerCatalogo_Funcionario_DevuelveElCatalogo()
    {
        Catalogo catalogo = servicioEquipamiento.ObtenerCatalogo(CrearUsuarioDeTipo(new FuncionarioCentroEquipamiento()));

        Assert.AreSame(repositorioCatalogo.Obtener(), catalogo);
    }

    [TestMethod]
    public void ObtenerCatalogo_Docente_LanzaUsuarioNoAutorizadoExcepcion()
    {
        var docente = CrearUsuarioDeTipo(new Docente());

        Assert.ThrowsExactly<UsuarioNoAutorizadoExcepcion>(() => servicioEquipamiento.ObtenerCatalogo(docente));
    }

    [TestMethod]
    public void ModificarTipo_Docente_LanzaUsuarioNoAutorizadoExcepcion()
    {
        var tipo = RegistrarTipoComoSupervisor(NombreTipo);
        var docente = CrearUsuarioDeTipo(new Docente());

        Assert.ThrowsExactly<UsuarioNoAutorizadoExcepcion>(() => servicioEquipamiento.ModificarTipo(docente,
            catalogo, tipo, NombreTipo, DescripcionTipo, DuracionValida, false, Categoria.Computacion));
    }

    [TestMethod]
    public void Discontinuar_Funcionario_LanzaUsuarioNoAutorizadoExcepcion()
    {
        var tipo = RegistrarTipoComoSupervisor(NombreTipo);
        var funcionario = CrearUsuarioDeTipo(new FuncionarioCentroEquipamiento());

        Assert.ThrowsExactly<UsuarioNoAutorizadoExcepcion>(() => servicioEquipamiento.Discontinuar(funcionario, tipo));
    }

    [TestMethod]
    public void Reactivar_Docente_LanzaUsuarioNoAutorizadoExcepcion()
    {
        var tipo = RegistrarTipoComoSupervisor(NombreTipo);
        var docente = CrearUsuarioDeTipo(new Docente());

        Assert.ThrowsExactly<UsuarioNoAutorizadoExcepcion>(() => servicioEquipamiento.Reactivar(docente, tipo));
    }

    [TestMethod]
    public void BuscarTipos_PorCategoria_DevuelveSoloLosDeEsaCategoria()
    {
        var supervisor = CrearUsuarioDeTipo(new Supervisor());
        RegistrarTipoComoSupervisor(NombreTipo);
        servicioEquipamiento.RegistrarTipo(supervisor, catalogo, OtroNombreTipo, DescripcionTipo, DuracionValida,
            false, Categoria.Audiovisual);

        IReadOnlyList<TipoEquipamiento> encontrados =
            servicioEquipamiento.BuscarTipos(supervisor, catalogo, null, Categoria.Audiovisual);

        Assert.HasCount(1, encontrados);
    }

    [TestMethod]
    public void BuscarTipos_TiposDeOtroCatalogo_NoLosIncluye()
    {
        var supervisor = CrearUsuarioDeTipo(new Supervisor());
        var otroCatalogo = new Catalogo { Nombre = NombreCatalogoNuevo };
        servicioEquipamiento.RegistrarTipo(supervisor, otroCatalogo, NombreTipo, DescripcionTipo, DuracionValida,
            false, Categoria.Computacion);

        IReadOnlyList<TipoEquipamiento> encontrados = servicioEquipamiento.BuscarTipos(supervisor, catalogo, null, null);

        Assert.IsEmpty(encontrados);
    }

    [TestMethod]
    public void ModificarUnidad_DatosValidos_ActualizaLaUbicacion()
    {
        var tipo = RegistrarTipoComoSupervisor(NombreTipo);
        var unidad = RegistrarUnidadComoFuncionario(tipo, IdentificacionValida, null);

        servicioEquipamiento.ModificarUnidad(CrearUsuarioDeTipo(new FuncionarioCentroEquipamiento()), catalogo, unidad,
            OtraUbicacion, null, null);

        Assert.AreEqual(OtraUbicacion, unidad.Ubicacion);
    }

    [TestMethod]
    public void ModificarUnidad_Docente_LanzaUsuarioNoAutorizadoExcepcion()
    {
        var tipo = RegistrarTipoComoSupervisor(NombreTipo);
        var unidad = RegistrarUnidadComoFuncionario(tipo, IdentificacionValida, null);
        var docente = CrearUsuarioDeTipo(new Docente());

        Assert.ThrowsExactly<UsuarioNoAutorizadoExcepcion>(
            () => servicioEquipamiento.ModificarUnidad(docente, catalogo, unidad, OtraUbicacion, null, null));
    }

    [TestMethod]
    public void ModificarUnidad_NumeroSerieUsadoEnOtroCatalogo_LanzaNumeroSerieDuplicadoExcepcion()
    {
        var tipo = RegistrarTipoComoSupervisor(NombreTipo);
        var unidad = RegistrarUnidadComoFuncionario(tipo, IdentificacionValida, null);
        AgregarOtroCatalogoConUnidad(OtraIdentificacion, NumeroSerieValido);

        Assert.ThrowsExactly<NumeroSerieDuplicadoExcepcion>(() => servicioEquipamiento.ModificarUnidad(
            CrearUsuarioDeTipo(new FuncionarioCentroEquipamiento()), catalogo, unidad, UbicacionValida,
            NumeroSerieValido, null));
    }

    [TestMethod]
    public void ModificarUnidad_ConservaSuNumeroSerie_ActualizaLaUbicacion()
    {
        var tipo = RegistrarTipoComoSupervisor(NombreTipo);
        var unidad = RegistrarUnidadComoFuncionario(tipo, IdentificacionValida, NumeroSerieValido);

        servicioEquipamiento.ModificarUnidad(CrearUsuarioDeTipo(new FuncionarioCentroEquipamiento()), catalogo, unidad,
            OtraUbicacion, NumeroSerieValido, null);

        Assert.AreEqual(OtraUbicacion, unidad.Ubicacion);
    }

    [TestMethod]
    public void ModificarUnidad_DatosValidos_GuardaElCatalogo()
    {
        var tipo = AgregarTipoAlCatalogo(NombreTipo);
        var unidad = new UnidadFisica(IdentificacionValida, UbicacionValida, null);
        tipo.AgregarUnidadFisica(unidad);

        servicioEquipamiento.ModificarUnidad(CrearUsuarioDeTipo(new FuncionarioCentroEquipamiento()), catalogo, unidad,
            OtraUbicacion, null, null);

        Assert.Contains(catalogo, repositorioCatalogo.CatalogosActualizados);
    }

    [TestMethod]
    public void EnviarAMantenimiento_Docente_LanzaUsuarioNoAutorizadoExcepcion()
    {
        var tipo = RegistrarTipoComoSupervisor(NombreTipo);
        var unidad = RegistrarUnidadComoFuncionario(tipo, IdentificacionValida, null);
        var docente = CrearUsuarioDeTipo(new Docente());

        Assert.ThrowsExactly<UsuarioNoAutorizadoExcepcion>(
            () => servicioEquipamiento.EnviarAMantenimiento(docente, unidad));
    }

    [TestMethod]
    public void MarcarDisponible_Docente_LanzaUsuarioNoAutorizadoExcepcion()
    {
        var tipo = RegistrarTipoComoSupervisor(NombreTipo);
        var unidad = RegistrarUnidadComoFuncionario(tipo, IdentificacionValida, null);
        var docente = CrearUsuarioDeTipo(new Docente());

        Assert.ThrowsExactly<UsuarioNoAutorizadoExcepcion>(() => servicioEquipamiento.MarcarDisponible(docente, unidad));
    }

    [TestMethod]
    public void DarDeBaja_Docente_LanzaUsuarioNoAutorizadoExcepcion()
    {
        var tipo = RegistrarTipoComoSupervisor(NombreTipo);
        var unidad = RegistrarUnidadComoFuncionario(tipo, IdentificacionValida, null);
        var docente = CrearUsuarioDeTipo(new Docente());

        Assert.ThrowsExactly<UsuarioNoAutorizadoExcepcion>(() => servicioEquipamiento.DarDeBaja(docente, unidad));
    }

    [TestMethod]
    public void CambiarNombreCatalogo_SolicitanteNulo_LanzaUsuarioNuloExcepcion()
    {
        Usuario solicitanteNulo = null!;

        Assert.ThrowsExactly<UsuarioNuloExcepcion>(
            () => servicioEquipamiento.CambiarNombreCatalogo(solicitanteNulo, catalogo, NombreCatalogoNuevo));
    }

    [TestMethod]
    public void EnviarAMantenimiento_UnidadPrestada_LanzaOperacionNoPermitidaExcepcion()
    {
        var tipo = RegistrarTipoComoSupervisor(NombreTipo);
        var unidad = RegistrarUnidadComoFuncionario(tipo, IdentificacionValida, null);
        unidad.Prestar();

        Assert.ThrowsExactly<OperacionNoPermitidaExcepcion>(() => servicioEquipamiento.EnviarAMantenimiento(
            CrearUsuarioDeTipo(new FuncionarioCentroEquipamiento()), unidad));
    }

    [TestMethod]
    public void MarcarDisponible_UnidadPrestada_LanzaOperacionNoPermitidaExcepcion()
    {
        var tipo = RegistrarTipoComoSupervisor(NombreTipo);
        var unidad = RegistrarUnidadComoFuncionario(tipo, IdentificacionValida, null);
        unidad.Prestar();

        Assert.ThrowsExactly<OperacionNoPermitidaExcepcion>(() => servicioEquipamiento.MarcarDisponible(
            CrearUsuarioDeTipo(new FuncionarioCentroEquipamiento()), unidad));
    }
}
