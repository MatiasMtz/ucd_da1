using UCD.Dominio.Usuarios;
using UCD.Dominio.Usuarios.Tipos;
using UCD.Dominio.Excepciones;
using UCD.Dominio.Equipamiento;
using UCD.Servicios.Equipamiento;
using UCD.Servicios.Tests.Fakes;

namespace UCD.Servicios.Tests.Equipamiento;

[TestClass]
public class ServicioConsultaCatalogoTest
{
    private const string NombreCatalogo = "Nuevo Catálogo UCD";

    private const int CantidadCategoriaComputacion = 3;
    private const int CantidadTipoEquipamientoActivos = 3;
    private const int CantidadTipoEquipamientoDiscontinuados = 2;
    private const int MinimoBuscadoUnidadesFisicasDisponibles = 3;
    private const int TiposEquipamientoQueAlcanzanElMinimo = 2;

    private const string DniValido = "12345672";
    private const string NombreValido = "Juan";
    private const string ApellidoValido = "Pérez";
    private const string EmailValido = "juan@ucd.edu.uy";
    private const string ContraseñaValida = "Clave1234";

    private static TipoEquipamiento CrearTipoEquipamientoDe(Categoria categoria)
    {
        return new TipoEquipamiento
        {
            Nombre = "Equipamiento UCD",
            Categoria = categoria,
            DuracionMaximaDias = 5
        };
    }

    private static Catalogo CrearCatalogoConTiposDeVariasCategorias()
    {
        var catalogoValido = new Catalogo{Nombre = NombreCatalogo};

        catalogoValido.AgregarTipoEquipamiento(CrearTipoEquipamientoDe(Categoria.Electronica));
        catalogoValido.AgregarTipoEquipamiento(CrearTipoEquipamientoDe(Categoria.Electronica));
        catalogoValido.AgregarTipoEquipamiento(CrearTipoEquipamientoDe(Categoria.Computacion));
        catalogoValido.AgregarTipoEquipamiento(CrearTipoEquipamientoDe(Categoria.Computacion));
        catalogoValido.AgregarTipoEquipamiento(CrearTipoEquipamientoDe(Categoria.Computacion));
        catalogoValido.AgregarTipoEquipamiento(CrearTipoEquipamientoDe(Categoria.Laboratorio));

        return catalogoValido;
    }

    private static Catalogo CrearCatalogoConTiposActivosYDiscontinuados()
    {
        var catalogoValido = new Catalogo{Nombre = NombreCatalogo};

        var tipoEquipamiento1 = CrearTipoEquipamientoDe(Categoria.Electronica);
        var tipoEquipamiento2 = CrearTipoEquipamientoDe(Categoria.Computacion);
        tipoEquipamiento1.Discontinuar();
        tipoEquipamiento2.Discontinuar();
        catalogoValido.AgregarTipoEquipamiento(CrearTipoEquipamientoDe(Categoria.Computacion));
        catalogoValido.AgregarTipoEquipamiento(tipoEquipamiento1);
        catalogoValido.AgregarTipoEquipamiento(CrearTipoEquipamientoDe(Categoria.Electronica));
        catalogoValido.AgregarTipoEquipamiento(tipoEquipamiento2);
        catalogoValido.AgregarTipoEquipamiento(CrearTipoEquipamientoDe(Categoria.Computacion));

        return catalogoValido;
    }

    private static Usuario CrearUsuarioConPermisos()
    {
        var usuario = new Usuario(DniValido, NombreValido, ApellidoValido, EmailValido, ContraseñaValida);
        usuario.CambiarTipo(new Estudiante());
        return usuario;
    }

    private static Usuario CrearUsuarioSinPermisos()
    {
        var usuario = new Usuario(DniValido, NombreValido, ApellidoValido, EmailValido, ContraseñaValida);
        return usuario;
    }

    private static Usuario CrearUsuarioConPermisosDesactivado()
    {
        var usuario = new Usuario(DniValido, NombreValido, ApellidoValido, EmailValido, ContraseñaValida);
        usuario.CambiarTipo(new Estudiante());
        usuario.Desactivar();
        return usuario;
    }

    private static ServicioConsultaCatalogo CrearServicioCon(Catalogo catalogo)
    {
        var repositorioFake = new RepositorioCatalogoFake();
        repositorioFake.Guardar(catalogo);
        var servicioConsultaCatalogo = new ServicioConsultaCatalogo(repositorioFake);
        return servicioConsultaCatalogo;
    }

    private static UnidadFisica CrearUnidadFisicaValida(string identificacion)
    {
        var unidad = new UnidadFisica(identificacion, "Depósito Central", "PF3A7X21");
        return unidad;
    }

    [TestMethod]
    public void Constructor_RepositorioNulo_LanzaRepositorioNuloExcepcion()
    {
        Assert.ThrowsExactly<RepositorioNuloExcepcion>(() => new ServicioConsultaCatalogo(null!));
    }

    [TestMethod]
    public void Consultar_CatalogoSinTipos_DevuelveListaVacia()
    {
        var repositorioFake = new RepositorioCatalogoFake();
        var servicioConsultaCatalogo = new ServicioConsultaCatalogo(repositorioFake);
        const Categoria categoriaCualquiera = Categoria.Computacion;
        var usuario = CrearUsuarioConPermisos();
        var filtro = new FiltroCatalogo { Categoria = categoriaCualquiera };

        var tiposEncontrados = servicioConsultaCatalogo.Consultar(usuario, filtro);

        Assert.IsEmpty(tiposEncontrados);
    }

    [TestMethod]
    public void Consultar_FiltroPorCategoria_DevuelveSoloLosDeLaCategoria()
    {
        var servicioConCatalogoCargado = CrearServicioCon(CrearCatalogoConTiposDeVariasCategorias());
        const Categoria categoriaABuscar = Categoria.Computacion;
        var usuario = CrearUsuarioConPermisos();
        var filtro = new FiltroCatalogo { Categoria = categoriaABuscar };

        var tiposEncontradosConCategoria = servicioConCatalogoCargado.Consultar(usuario, filtro);

        Assert.HasCount(CantidadCategoriaComputacion, tiposEncontradosConCategoria);
        Assert.IsTrue(tiposEncontradosConCategoria.All(tipoEncontrado => tipoEncontrado.Categoria == categoriaABuscar));
    }

    [TestMethod]
    public void Consultar_CategoriaSinTipos_DevuelveListaVacia()
    {
        var servicioConCatalogoCargado = CrearServicioCon(CrearCatalogoConTiposDeVariasCategorias());
        const Categoria categoriaABuscar = Categoria.Accesorios;
        var usuario = CrearUsuarioConPermisos();
        var filtro = new FiltroCatalogo { Categoria = categoriaABuscar };

        var tiposEncontradosConCategoria = servicioConCatalogoCargado.Consultar(usuario, filtro);

        Assert.IsEmpty(tiposEncontradosConCategoria);
    }

    [TestMethod]
    public void Consultar_CatalogoConActivosYDiscontinuados_DevuelveSoloLosDelEstadoDiscontinuado()
    {
        var servicioConsultaCatalogo = CrearServicioCon(CrearCatalogoConTiposActivosYDiscontinuados());
        const EstadoTipoEquipamiento estadoABuscar = EstadoTipoEquipamiento.Discontinuado;
        var usuario = CrearUsuarioConPermisos();
        var filtro = new FiltroCatalogo { Estado = estadoABuscar };

        var tiposEquipamientoConMismoEstado = servicioConsultaCatalogo.Consultar(usuario, filtro);

        Assert.HasCount(CantidadTipoEquipamientoDiscontinuados, tiposEquipamientoConMismoEstado);
        Assert.IsTrue(tiposEquipamientoConMismoEstado.All(tipoEquipamiento => tipoEquipamiento.Estado == estadoABuscar));
    }

    [TestMethod]
    public void Consultar_CatalogoConActivosYDiscontinuados_DevuelveSoloLosDelEstadoActivo()
    {
        var servicioConsultaCatalogo = CrearServicioCon(CrearCatalogoConTiposActivosYDiscontinuados());
        const EstadoTipoEquipamiento estadoABuscar = EstadoTipoEquipamiento.Activo;
        var usuario = CrearUsuarioConPermisos();
        var filtro = new FiltroCatalogo { Estado = estadoABuscar };

        var tiposEquipamientoConMismoEstado = servicioConsultaCatalogo.Consultar(usuario, filtro);

        Assert.HasCount(CantidadTipoEquipamientoActivos, tiposEquipamientoConMismoEstado);
        Assert.IsTrue(tiposEquipamientoConMismoEstado.All(tipoEquipamiento => tipoEquipamiento.Estado == estadoABuscar));
    }

    [TestMethod]
    public void Consultar_UsuarioSinPermisos_LanzaUsuarioNoAutorizadoExcepcion()
    {
        var servicioConsultaCatalogo = CrearServicioCon(new Catalogo{Nombre = NombreCatalogo});
        var usuario = CrearUsuarioSinPermisos();
        var filtro = new FiltroCatalogo();

        Assert.ThrowsExactly<UsuarioNoAutorizadoExcepcion>(() => servicioConsultaCatalogo.Consultar(usuario, filtro));
    }

    [TestMethod]
    public void Consultar_UsuarioConPermisosDesactivado_LanzaUsuarioNoAutorizadoExcepcion()
    {
        var servicioConsultaCatalogo = CrearServicioCon(new Catalogo{Nombre = NombreCatalogo});
        var usuario = CrearUsuarioConPermisosDesactivado();
        var filtro = new FiltroCatalogo();

        Assert.ThrowsExactly<UsuarioNoAutorizadoExcepcion>(() => servicioConsultaCatalogo.Consultar(usuario, filtro));
    }

    [TestMethod]
    public void Consultar_UsuarioNulo_LanzaUsuarioNuloExcepcion()
    {
        var servicioConsultaCatalogo = CrearServicioCon(new Catalogo{Nombre = NombreCatalogo});
        var filtro = new FiltroCatalogo();

        Assert.ThrowsExactly<UsuarioNuloExcepcion>(() => servicioConsultaCatalogo.Consultar(null!, filtro));
    }

    [TestMethod]
    public void Consultar_FiltroPorMinimoDisponibles_DevuelveSoloLosQueLoAlcanzan()
    {
        var catalogoValido = new Catalogo{Nombre = NombreCatalogo};
        var tipoEquipamiento1 = CrearTipoEquipamientoDe(Categoria.Electronica);
        var tipoEquipamiento2 = CrearTipoEquipamientoDe(Categoria.Computacion);
        var tipoEquipamiento3 = CrearTipoEquipamientoDe(Categoria.Electronica);
        var tipoEquipamiento4 = CrearTipoEquipamientoDe(Categoria.Computacion);

        var unidadFisica1 = CrearUnidadFisicaValida("EQP-0042");
        var unidadFisica2 = CrearUnidadFisicaValida("EQP-0043");
        var unidadFisica3 = CrearUnidadFisicaValida("EQP-0044");
        var unidadFisica4 = CrearUnidadFisicaValida("EQP-0045");
        var unidadFisica5 = CrearUnidadFisicaValida("EQP-0046");
        var unidadFisica6 = CrearUnidadFisicaValida("EQP-0047");
        var unidadFisica7 = CrearUnidadFisicaValida("EQP-0048");
        var unidadFisica8 = CrearUnidadFisicaValida("EQP-0049");
        var unidadFisica9 = CrearUnidadFisicaValida("EQP-0050");
        var unidadFisica10 = CrearUnidadFisicaValida("EQP-0051");
        var unidadFisica11 = CrearUnidadFisicaValida("EQP-0052");
        var unidadFisica12 = CrearUnidadFisicaValida("EQP-0053");
        var unidadFisica13 = CrearUnidadFisicaValida("EQP-0054");
        var unidadFisica14 = CrearUnidadFisicaValida("EQP-0055");
        var unidadFisica15 = CrearUnidadFisicaValida("EQP-0056");
        var unidadFisica16 = CrearUnidadFisicaValida("EQP-0057");
        var unidadFisica17 = CrearUnidadFisicaValida("EQP-0058");
        var unidadFisica18 = CrearUnidadFisicaValida("EQP-0059");

        unidadFisica1.Prestar();
        unidadFisica2.Prestar();
        unidadFisica3.Prestar();
        unidadFisica4.Prestar();
        unidadFisica13.Prestar();
        unidadFisica14.Prestar();
        unidadFisica15.Prestar();
        unidadFisica16.Prestar();

        tipoEquipamiento1.AgregarUnidadFisica(unidadFisica1);
        tipoEquipamiento1.AgregarUnidadFisica(unidadFisica2);
        tipoEquipamiento1.AgregarUnidadFisica(unidadFisica3);
        tipoEquipamiento1.AgregarUnidadFisica(unidadFisica4);
        tipoEquipamiento1.AgregarUnidadFisica(unidadFisica5);
        tipoEquipamiento1.AgregarUnidadFisica(unidadFisica6);
        tipoEquipamiento1.AgregarUnidadFisica(unidadFisica7);
        tipoEquipamiento1.AgregarUnidadFisica(unidadFisica8);
        tipoEquipamiento1.AgregarUnidadFisica(unidadFisica9);

        tipoEquipamiento2.AgregarUnidadFisica(unidadFisica10);
        tipoEquipamiento2.AgregarUnidadFisica(unidadFisica11);
        tipoEquipamiento2.AgregarUnidadFisica(unidadFisica12);

        tipoEquipamiento3.AgregarUnidadFisica(unidadFisica13);
        tipoEquipamiento3.AgregarUnidadFisica(unidadFisica14);
        tipoEquipamiento3.AgregarUnidadFisica(unidadFisica15);
        tipoEquipamiento3.AgregarUnidadFisica(unidadFisica16);
        tipoEquipamiento3.AgregarUnidadFisica(unidadFisica17);
        tipoEquipamiento3.AgregarUnidadFisica(unidadFisica18);

        catalogoValido.AgregarTipoEquipamiento(tipoEquipamiento3);
        catalogoValido.AgregarTipoEquipamiento(tipoEquipamiento2);
        catalogoValido.AgregarTipoEquipamiento(tipoEquipamiento4);
        catalogoValido.AgregarTipoEquipamiento(tipoEquipamiento1);

        var servicioConsultaCatalogo = CrearServicioCon(catalogoValido);
        var usuario = CrearUsuarioConPermisos();
        var filtro = new FiltroCatalogo{ MinimoDisponibles = MinimoBuscadoUnidadesFisicasDisponibles };

        var tiposEquipamientoConMinimoDisponible = servicioConsultaCatalogo.Consultar(usuario, filtro);

        Assert.HasCount(TiposEquipamientoQueAlcanzanElMinimo, tiposEquipamientoConMinimoDisponible);
        Assert.IsTrue(
            tiposEquipamientoConMinimoDisponible.All(tipoEquipamiento => tipoEquipamiento.CantidadUnidadesEn(EstadoUnidadFisica.Disponible) >= MinimoBuscadoUnidadesFisicasDisponibles));
    }
}
