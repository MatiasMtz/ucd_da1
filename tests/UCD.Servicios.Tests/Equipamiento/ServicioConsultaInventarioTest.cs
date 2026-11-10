using UCD.Dominio.Equipamiento;
using UCD.Dominio.Excepciones;
using UCD.Dominio.Usuarios;
using UCD.Dominio.Usuarios.Tipos;
using UCD.Servicios.Equipamiento;
using UCD.Servicios.Excepciones;
using UCD.Servicios.Tests.Fakes;

namespace UCD.Servicios.Tests.Equipamiento;

[TestClass]
public class ServicioConsultaInventarioTest
{
    private const int SinUnidades = 0;
    private const int CantidadDisponibles = 4;
    private const int CantidadPrestadas = 3;
    private const int CantidadEnMantenimiento = 2;
    private const int CantidadDadasDeBaja = 1;
    private const int CantidadTiposDeComputacion = 3;
    private const string NombreCatalogo = "Nuevo Catálogo UCD";
    private const int CantidadTiposDeComputacionActivosYDiscontinuados = 2;

    private const int TotalDeUnidades =
        CantidadDisponibles + CantidadPrestadas + CantidadEnMantenimiento + CantidadDadasDeBaja;

    private const int DuracionMaximaValida = 5;

    private const string NombreTipoEquipamiento = "Equipamiento UCD";
    private const string UbicacionValida = "Depósito Central";
    private const string PrefijoDisponibles = "DIS";
    private const string PrefijoPrestadas = "PRE";
    private const string PrefijoEnMantenimiento = "MAN";
    private const string PrefijoDadasDeBaja = "BAJ";
    private const string DniValido = "12345672";
    private const string NombreValido = "Juan";
    private const string ApellidoValido = "Pérez";
    private const string EmailValido = "juan@ucd.edu.uy";
    private const string ContraseñaValida = "Clave1234";
    private const string NombreCamara = "Cámara digital Canon EOS";
    private const string NombreKit = "Kit de Arduino para robótica";
    private const string NombreNotebook = "Notebook Lenovo ThinkPad T14";
    private const string NombreProyector = "Proyector Epson PowerLite";

    private int tiposCreados;

    private TipoEquipamiento CrearTipoEquipamientoDe(Categoria categoria)
    {
        return new TipoEquipamiento
        {
            Nombre = $"{NombreTipoEquipamiento} {++tiposCreados}",
            Categoria = categoria,
            DuracionMaximaDias = DuracionMaximaValida
        };
    }

    private static UnidadFisica CrearUnidadFisicaValida(string identificacion)
    {
        return new UnidadFisica(identificacion, UbicacionValida, null);
    }

    private TipoEquipamiento CrearTipoEquipamientoConDisponibles(int unidadesDisponibles)
    {
        var tipoEquipamiento = CrearTipoEquipamientoDe(Categoria.Computacion);
        for (var numero = 0; numero < unidadesDisponibles; numero++)
        {
            tipoEquipamiento.AgregarUnidadFisica(CrearUnidadFisicaValida($"{PrefijoDisponibles}-{numero:D4}"));
        }

        return tipoEquipamiento;
    }

    private static void AgregarUnidadesPrestadas(TipoEquipamiento tipoEquipamiento)
    {
        for (var numero = 0; numero < CantidadPrestadas; numero++)
        {
            var unidad = CrearUnidadFisicaValida($"{PrefijoPrestadas}-{numero:D4}");
            unidad.Prestar();
            tipoEquipamiento.AgregarUnidadFisica(unidad);
        }
    }

    private static void AgregarUnidadesEnMantenimiento(TipoEquipamiento tipoEquipamiento)
    {
        for (var numero = 0; numero < CantidadEnMantenimiento; numero++)
        {
            var unidad = CrearUnidadFisicaValida($"{PrefijoEnMantenimiento}-{numero:D4}");
            unidad.EnviarAMantenimiento();
            tipoEquipamiento.AgregarUnidadFisica(unidad);
        }
    }

    private static void AgregarUnidadesDadasDeBaja(TipoEquipamiento tipoEquipamiento)
    {
        for (var numero = 0; numero < CantidadDadasDeBaja; numero++)
        {
            var unidad = CrearUnidadFisicaValida($"{PrefijoDadasDeBaja}-{numero:D4}");
            unidad.DarDeBaja();
            tipoEquipamiento.AgregarUnidadFisica(unidad);
        }
    }

    private TipoEquipamiento CrearTipoEquipamientoConUnidadesEnLosCuatroEstados()
    {
        var tipoEquipamiento = CrearTipoEquipamientoConDisponibles(CantidadDisponibles);
        AgregarUnidadesPrestadas(tipoEquipamiento);
        AgregarUnidadesEnMantenimiento(tipoEquipamiento);
        AgregarUnidadesDadasDeBaja(tipoEquipamiento);
        return tipoEquipamiento;
    }

    private static Usuario CrearUsuarioConPermisoDeInventario()
    {
        var usuario = new Usuario(DniValido, NombreValido, ApellidoValido, EmailValido, ContraseñaValida);
        usuario.CambiarTipo(new Supervisor());
        return usuario;
    }

    private static Usuario CrearUsuarioSinPermisoDeInventario()
    {
        var usuario = new Usuario(DniValido, NombreValido, ApellidoValido, EmailValido, ContraseñaValida);
        usuario.CambiarTipo(new Estudiante());
        return usuario;
    }

    private static Usuario CrearUsuarioConPermisoDeInventarioDesactivado()
    {
        var usuario = CrearUsuarioConPermisoDeInventario();
        usuario.Desactivar();
        return usuario;
    }

    private static ServicioConsultaInventario CrearServicio()
    {
        return new ServicioConsultaInventario(new RepositorioCatalogoFake());
    }

    private Catalogo CrearCatalogoConTiposDeVariasCategorias()
    {
        var catalogo = new Catalogo { Nombre = NombreCatalogo };

        catalogo.AgregarTipoEquipamiento(CrearTipoEquipamientoDe(Categoria.Electronica));
        catalogo.AgregarTipoEquipamiento(CrearTipoEquipamientoDe(Categoria.Computacion));
        catalogo.AgregarTipoEquipamiento(CrearTipoEquipamientoDe(Categoria.Audiovisual));
        catalogo.AgregarTipoEquipamiento(CrearTipoEquipamientoDe(Categoria.Computacion));
        catalogo.AgregarTipoEquipamiento(CrearTipoEquipamientoDe(Categoria.Laboratorio));
        catalogo.AgregarTipoEquipamiento(CrearTipoEquipamientoDe(Categoria.Computacion));

        return catalogo;
    }

    private Catalogo CrearCatalogoConTipoActivoYTipoDiscontinuado()
    {
        var catalogo = new Catalogo { Nombre = NombreCatalogo };

        var tipoDeOtraCategoriaDiscontinuado = CrearTipoEquipamientoDe(Categoria.Electronica);
        tipoDeOtraCategoriaDiscontinuado.Discontinuar();
        catalogo.AgregarTipoEquipamiento(tipoDeOtraCategoriaDiscontinuado);

        catalogo.AgregarTipoEquipamiento(CrearTipoEquipamientoDe(Categoria.Computacion));

        var tipoDiscontinuado = CrearTipoEquipamientoDe(Categoria.Computacion);
        tipoDiscontinuado.Discontinuar();
        catalogo.AgregarTipoEquipamiento(tipoDiscontinuado);

        return catalogo;
    }

    private static TipoEquipamiento CrearTipoEquipamientoLlamado(string nombre)
    {
        return new TipoEquipamiento
        {
            Nombre = nombre,
            Categoria = Categoria.Computacion,
            DuracionMaximaDias = DuracionMaximaValida
        };
    }

    private static Catalogo CrearCatalogoConTiposEnDesorden()
    {
        var catalogo = new Catalogo { Nombre = NombreCatalogo };

        catalogo.AgregarTipoEquipamiento(CrearTipoEquipamientoLlamado(NombreProyector));
        catalogo.AgregarTipoEquipamiento(CrearTipoEquipamientoLlamado(NombreCamara));
        catalogo.AgregarTipoEquipamiento(CrearTipoEquipamientoLlamado(NombreNotebook));
        catalogo.AgregarTipoEquipamiento(CrearTipoEquipamientoLlamado(NombreKit));

        return catalogo;
    }

    [TestMethod]
    public void Constructor_RepositorioNulo_LanzaRepositorioNuloExcepcion()
    {
        Assert.ThrowsExactly<RepositorioNuloExcepcion>(() => new ServicioConsultaInventario(null!));
    }

    [TestMethod]
    public void ConsultarPorTipo_TipoSinUnidades_DevuelveCeroDisponibles()
    {
        var servicioConsultaInventario = CrearServicio();
        var tipoSinUnidades = CrearTipoEquipamientoDe(Categoria.Computacion);
        var usuario = CrearUsuarioConPermisoDeInventario();

        var inventario = servicioConsultaInventario.ConsultarPorTipo(usuario, tipoSinUnidades);

        Assert.AreEqual(SinUnidades, inventario.Disponibles);
    }

    [TestMethod]
    public void ConsultarPorTipo_TipoConUnidadesDisponibles_DevuelveLaCantidadDeDisponibles()
    {
        var servicioConsultaInventario = CrearServicio();
        var tipoConDisponibles = CrearTipoEquipamientoConDisponibles(CantidadDisponibles);
        var usuario = CrearUsuarioConPermisoDeInventario();

        var inventario = servicioConsultaInventario.ConsultarPorTipo(usuario, tipoConDisponibles);

        Assert.AreEqual(CantidadDisponibles, inventario.Disponibles);
    }

    [TestMethod]
    public void ConsultarPorTipo_TipoConUnidadesEnLosCuatroEstados_DevuelveLaCantidadDeCadaEstado()
    {
        var servicioConsultaInventario = CrearServicio();
        var tipoConLosCuatroEstados = CrearTipoEquipamientoConUnidadesEnLosCuatroEstados();
        var usuario = CrearUsuarioConPermisoDeInventario();

        var inventario = servicioConsultaInventario.ConsultarPorTipo(usuario, tipoConLosCuatroEstados);

        Assert.AreEqual(CantidadDisponibles, inventario.Disponibles);
        Assert.AreEqual(CantidadPrestadas, inventario.Prestadas);
        Assert.AreEqual(CantidadEnMantenimiento, inventario.EnMantenimiento);
        Assert.AreEqual(CantidadDadasDeBaja, inventario.DadasDeBaja);
    }

    [TestMethod]
    public void ConsultarPorTipo_TipoConUnidadesEnLosCuatroEstados_DevuelveElTotalDeUnidades()
    {
        var servicioConsultaInventario = CrearServicio();
        var tipoConLosCuatroEstados = CrearTipoEquipamientoConUnidadesEnLosCuatroEstados();
        var usuario = CrearUsuarioConPermisoDeInventario();

        var inventario = servicioConsultaInventario.ConsultarPorTipo(usuario, tipoConLosCuatroEstados);

        Assert.AreEqual(TotalDeUnidades, inventario.Total);
    }

    [TestMethod]
    public void ConsultarPorTipo_TipoDeLaboratorio_DevuelveElNombreYLaCategoriaDelTipo()
    {
        var servicioConsultaInventario = CrearServicio();
        const Categoria categoriaDelTipo = Categoria.Laboratorio;
        var tipoEquipamiento = CrearTipoEquipamientoDe(categoriaDelTipo);
        var usuario = CrearUsuarioConPermisoDeInventario();

        var inventario = servicioConsultaInventario.ConsultarPorTipo(usuario, tipoEquipamiento);

        Assert.AreEqual(tipoEquipamiento.Nombre, inventario.NombreTipo);
        Assert.AreEqual(categoriaDelTipo, inventario.Categoria);
    }

    [TestMethod]
    public void ConsultarPorTipo_UsuarioSinPermisoDeInventario_LanzaUsuarioNoAutorizadoExcepcion()
    {
        var servicioConsultaInventario = CrearServicio();
        var tipoEquipamiento = CrearTipoEquipamientoDe(Categoria.Computacion);
        var usuario = CrearUsuarioSinPermisoDeInventario();

        Assert.ThrowsExactly<UsuarioNoAutorizadoExcepcion>(
            () => servicioConsultaInventario.ConsultarPorTipo(usuario, tipoEquipamiento));
    }

    [TestMethod]
    public void ConsultarPorTipo_UsuarioConPermisoDesactivado_LanzaUsuarioNoAutorizadoExcepcion()
    {
        var servicioConsultaInventario = CrearServicio();
        var tipoEquipamiento = CrearTipoEquipamientoDe(Categoria.Computacion);
        var usuario = CrearUsuarioConPermisoDeInventarioDesactivado();

        Assert.ThrowsExactly<UsuarioNoAutorizadoExcepcion>(
            () => servicioConsultaInventario.ConsultarPorTipo(usuario, tipoEquipamiento));
    }

    [TestMethod]
    public void ConsultarPorTipo_UsuarioNulo_LanzaUsuarioNuloExcepcion()
    {
        var servicioConsultaInventario = CrearServicio();
        var tipoEquipamiento = CrearTipoEquipamientoDe(Categoria.Computacion);

        Assert.ThrowsExactly<UsuarioNuloExcepcion>(
            () => servicioConsultaInventario.ConsultarPorTipo(null!, tipoEquipamiento));
    }

    [TestMethod]
    public void ConsultarPorTipo_TipoEquipamientoNulo_LanzaTipoEquipamientoNuloExcepcion()
    {
        var servicioConsultaInventario = CrearServicio();
        var usuario = CrearUsuarioConPermisoDeInventario();

        Assert.ThrowsExactly<TipoEquipamientoNuloExcepcion>(
            () => servicioConsultaInventario.ConsultarPorTipo(usuario, null!));
    }

    [TestMethod]
    public void ConsultarPorCategoria_CatalogoSinTipos_DevuelveListaVacia()
    {
        var servicioConsultaInventario = CrearServicio();
        var catalogoSinTipos = new Catalogo { Nombre = NombreCatalogo };
        const Categoria categoriaCualquiera = Categoria.Computacion;
        var usuario = CrearUsuarioConPermisoDeInventario();

        var inventarios = servicioConsultaInventario.ConsultarPorCategoria(usuario, catalogoSinTipos, categoriaCualquiera);

        Assert.IsEmpty(inventarios);
    }

    [TestMethod]
    public void ConsultarPorCategoria_CatalogoConVariasCategorias_DevuelveSoloLosDeLaCategoria()
    {
        var servicioConsultaInventario = CrearServicio();
        var catalogo = CrearCatalogoConTiposDeVariasCategorias();
        const Categoria categoriaABuscar = Categoria.Computacion;
        var usuario = CrearUsuarioConPermisoDeInventario();

        var inventarios = servicioConsultaInventario.ConsultarPorCategoria(usuario, catalogo, categoriaABuscar);

        Assert.HasCount(CantidadTiposDeComputacion, inventarios);
        Assert.IsTrue(inventarios.All(inventario => inventario.Categoria == categoriaABuscar));
    }

    [TestMethod]
    public void ConsultarPorCategoria_CategoriaConTipoDiscontinuado_IncluyeElTipoDiscontinuado()
    {
        var servicioConsultaInventario = CrearServicio();
        var catalogo = CrearCatalogoConTipoActivoYTipoDiscontinuado();
        const Categoria categoriaABuscar = Categoria.Computacion;
        var usuario = CrearUsuarioConPermisoDeInventario();

        var inventarios = servicioConsultaInventario.ConsultarPorCategoria(usuario, catalogo, categoriaABuscar);

        Assert.HasCount(CantidadTiposDeComputacionActivosYDiscontinuados, inventarios);
        Assert.IsTrue(inventarios.Any(inventario => inventario.EstadoTipo == EstadoTipoEquipamiento.Discontinuado));
    }

    [TestMethod]
    public void ConsultarPorCategoria_UsuarioSinPermisoDeInventario_LanzaUsuarioNoAutorizadoExcepcion()
    {
        var servicioConsultaInventario = CrearServicio();
        var catalogo = CrearCatalogoConTiposDeVariasCategorias();
        const Categoria categoriaABuscar = Categoria.Computacion;
        var usuario = CrearUsuarioSinPermisoDeInventario();

        Assert.ThrowsExactly<UsuarioNoAutorizadoExcepcion>(
            () => servicioConsultaInventario.ConsultarPorCategoria(usuario, catalogo, categoriaABuscar));
    }

    [TestMethod]
    public void ConsultarPorCategoria_UsuarioNulo_LanzaUsuarioNuloExcepcion()
    {
        var servicioConsultaInventario = CrearServicio();
        var catalogo = CrearCatalogoConTiposDeVariasCategorias();
        const Categoria categoriaABuscar = Categoria.Computacion;

        Assert.ThrowsExactly<UsuarioNuloExcepcion>(
            () => servicioConsultaInventario.ConsultarPorCategoria(null!, catalogo, categoriaABuscar));
    }

    [TestMethod]
    public void ConsultarPorCategoria_CategoriaSinTiposEnElCatalogo_DevuelveListaVacia()
    {
        var servicioConsultaInventario = CrearServicio();
        var catalogo = CrearCatalogoConTiposDeVariasCategorias();
        const Categoria categoriaSinTipos = Categoria.Accesorios;
        var usuario = CrearUsuarioConPermisoDeInventario();

        var inventarios = servicioConsultaInventario.ConsultarPorCategoria(usuario, catalogo, categoriaSinTipos);

        Assert.IsEmpty(inventarios);
    }

    [TestMethod]
    public void ConsultarPorCategoria_TiposEnDesorden_DevuelveLosInventariosOrdenadosPorNombre()
    {
        var servicioConsultaInventario = CrearServicio();
        var catalogo = CrearCatalogoConTiposEnDesorden();
        const Categoria categoriaABuscar = Categoria.Computacion;
        var usuario = CrearUsuarioConPermisoDeInventario();
        var nombresEnOrdenAlfabetico = new List<string>
        {
            NombreCamara,
            NombreKit,
            NombreNotebook,
            NombreProyector
        };

        var inventarios = servicioConsultaInventario.ConsultarPorCategoria(usuario, catalogo, categoriaABuscar);

        CollectionAssert.AreEqual(
            nombresEnOrdenAlfabetico,
            inventarios.Select(inventario => inventario.NombreTipo).ToList());
    }

    [TestMethod]
    public void ConsultarPorCategoria_CatalogoNulo_LanzaCatalogoNuloExcepcion()
    {
        var servicioConsultaInventario = CrearServicio();
        var usuario = CrearUsuarioConPermisoDeInventario();

        Assert.ThrowsExactly<CatalogoNuloExcepcion>(
            () => servicioConsultaInventario.ConsultarPorCategoria(usuario, null!, Categoria.Computacion));
    }
}
