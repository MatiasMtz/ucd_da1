using UCD.Dominio.Usuarios;
using UCD.Dominio.Usuarios.Tipos;
using UCD.Dominio.Equipamiento;
using UCD.Dominio.Excepciones;
using UCD.Servicios.Equipamiento;
using UCD.Servicios.Excepciones;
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
    private const int CantidadTiposEquipamientoEnElCatalogo = 3;
    private const int CantidadUnidadesFisicasDisponibles = 4;

    private const string DniValido = "12345672";
    private const string NombreValido = "Juan";
    private const string ApellidoValido = "Pérez";
    private const string EmailValido = "juan@ucd.edu.uy";
    private const string ContraseñaValida = "Clave1234";

    private int tiposCreados;

    private TipoEquipamiento CrearTipoEquipamientoDe(Categoria categoria)
    {
        return new TipoEquipamiento
        {
            Nombre = $"Equipamiento UCD {++tiposCreados}",
            Categoria = categoria,
            DuracionMaximaDias = 5
        };
    }

    private Catalogo CrearCatalogoConTiposDeVariasCategorias()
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

    private Catalogo CrearCatalogoConTiposActivosYDiscontinuados()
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

    private static Usuario CrearUsuarioSupervisor()
    {
        var usuario = new Usuario(DniValido, NombreValido, ApellidoValido, EmailValido, ContraseñaValida);
        usuario.CambiarTipo(new Supervisor());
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

    private static ServicioConsultaCatalogo CrearServicio()
    {
        return new ServicioConsultaCatalogo(new RepositorioCatalogoFake());
    }

    private static UnidadFisica CrearUnidadFisicaValida(string identificacion)
    {
        var unidad = new UnidadFisica(identificacion, "Depósito Central", "PF3A7X21");
        return unidad;
    }

    private TipoEquipamiento CrearTipoEquipamientoCon(int disponibles, int prestadas)
    {
        var tipoEquipamiento = CrearTipoEquipamientoDe(Categoria.Computacion);
        for (int i = 0; i < disponibles; i++)
        {
            var id = $"DIS-{i:D4}";
            var unidadDisponible = CrearUnidadFisicaValida(id);
            tipoEquipamiento.AgregarUnidadFisica(unidadDisponible);
        }

        for (int i = 0; i < prestadas; i++)
        {
            var id = $"PRE-{i:D4}";
            var unidadPrestada = CrearUnidadFisicaValida(id);
            unidadPrestada.Prestar();
            tipoEquipamiento.AgregarUnidadFisica(unidadPrestada);
        }

        return tipoEquipamiento;
    }

    [TestMethod]
    public void Constructor_RepositorioNulo_LanzaRepositorioNuloExcepcion()
    {
        Assert.ThrowsExactly<RepositorioNuloExcepcion>(() => new ServicioConsultaCatalogo(null!));
    }

    [TestMethod]
    public void Consultar_CatalogoSinTipos_DevuelveListaVacia()
    {
        var servicioConsultaCatalogo = CrearServicio();
        var catalogoSinTipos = new Catalogo { Nombre = NombreCatalogo };
        const Categoria categoriaCualquiera = Categoria.Computacion;
        var usuario = CrearUsuarioConPermisos();
        var filtro = new FiltroCatalogo { Categoria = categoriaCualquiera };

        var tiposEncontrados = servicioConsultaCatalogo.Consultar(usuario, catalogoSinTipos, filtro);

        Assert.IsEmpty(tiposEncontrados);
    }

    [TestMethod]
    public void Consultar_FiltroPorCategoria_DevuelveSoloLosDeLaCategoria()
    {
        var servicioConsultaCatalogo = CrearServicio();
        var catalogo = CrearCatalogoConTiposDeVariasCategorias();
        const Categoria categoriaABuscar = Categoria.Computacion;
        var usuario = CrearUsuarioConPermisos();
        var filtro = new FiltroCatalogo { Categoria = categoriaABuscar };

        var tiposEncontradosConCategoria = servicioConsultaCatalogo.Consultar(usuario, catalogo, filtro);

        Assert.HasCount(CantidadCategoriaComputacion, tiposEncontradosConCategoria);
        Assert.IsTrue(tiposEncontradosConCategoria.All(tipoEncontrado => tipoEncontrado.Categoria == categoriaABuscar));
    }

    [TestMethod]
    public void Consultar_CategoriaSinTipos_DevuelveListaVacia()
    {
        var servicioConsultaCatalogo = CrearServicio();
        var catalogoSinTipos = new Catalogo { Nombre = NombreCatalogo };
        const Categoria categoriaABuscar = Categoria.Accesorios;
        var usuario = CrearUsuarioConPermisos();
        var filtro = new FiltroCatalogo { Categoria = categoriaABuscar };

        var tiposEncontradosConCategoria = servicioConsultaCatalogo.Consultar(usuario, catalogoSinTipos, filtro);

        Assert.IsEmpty(tiposEncontradosConCategoria);
    }

    [TestMethod]
    public void Consultar_SupervisorFiltraPorDiscontinuados_DevuelveLosDiscontinuados()
    {
        var servicioConsultaCatalogo = CrearServicio();
        var catalogo = CrearCatalogoConTiposActivosYDiscontinuados();
        const EstadoTipoEquipamiento estadoABuscar = EstadoTipoEquipamiento.Discontinuado;
        var usuario = CrearUsuarioSupervisor();
        var filtro = new FiltroCatalogo { Estado = estadoABuscar };

        var tiposEquipamientoConMismoEstado = servicioConsultaCatalogo.Consultar(usuario, catalogo, filtro);

        Assert.HasCount(CantidadTipoEquipamientoDiscontinuados, tiposEquipamientoConMismoEstado);
        Assert.IsTrue(tiposEquipamientoConMismoEstado.All(tipoEquipamiento => tipoEquipamiento.Estado == estadoABuscar));
    }

    [TestMethod]
    public void Consultar_CatalogoConActivosYDiscontinuados_DevuelveSoloLosDelEstadoActivo()
    {
        var servicioConsultaCatalogo = CrearServicio();
        var catalogo = CrearCatalogoConTiposActivosYDiscontinuados();
        const EstadoTipoEquipamiento estadoABuscar = EstadoTipoEquipamiento.Activo;
        var usuario = CrearUsuarioConPermisos();
        var filtro = new FiltroCatalogo { Estado = estadoABuscar };

        var tiposEquipamientoConMismoEstado = servicioConsultaCatalogo.Consultar(usuario, catalogo, filtro);

        Assert.HasCount(CantidadTipoEquipamientoActivos, tiposEquipamientoConMismoEstado);
        Assert.IsTrue(tiposEquipamientoConMismoEstado.All(tipoEquipamiento => tipoEquipamiento.Estado == estadoABuscar));
    }

    [TestMethod]
    public void Consultar_UsuarioSinPermisos_LanzaUsuarioNoAutorizadoExcepcion()
    {
        var servicioConsultaCatalogo = CrearServicio();
        var catalogo = new Catalogo { Nombre = NombreCatalogo };
        var usuario = CrearUsuarioSinPermisos();
        var filtro = new FiltroCatalogo();

        Assert.ThrowsExactly<UsuarioNoAutorizadoExcepcion>(() => servicioConsultaCatalogo.Consultar(usuario, catalogo, filtro));
    }

    [TestMethod]
    public void Consultar_UsuarioConPermisosDesactivado_LanzaUsuarioNoAutorizadoExcepcion()
    {
        var servicioConsultaCatalogo = CrearServicio();
        var catalogo = new Catalogo { Nombre = NombreCatalogo };
        var usuario = CrearUsuarioConPermisosDesactivado();
        var filtro = new FiltroCatalogo();

        Assert.ThrowsExactly<UsuarioNoAutorizadoExcepcion>(() => servicioConsultaCatalogo.Consultar(usuario, catalogo, filtro));
    }

    [TestMethod]
    public void Consultar_UsuarioNulo_LanzaUsuarioNuloExcepcion()
    {
        var servicioConsultaCatalogo = CrearServicio();
        var catalogo = new Catalogo { Nombre = NombreCatalogo };
        var filtro = new FiltroCatalogo();

        Assert.ThrowsExactly<UsuarioNuloExcepcion>(() => servicioConsultaCatalogo.Consultar(null!, catalogo, filtro));
    }

    [TestMethod]
    public void Consultar_FiltroPorMinimoDisponibles_DevuelveSoloLosQueLoAlcanzan()
    {
        var catalogoValido = new Catalogo{Nombre = NombreCatalogo};
        var tipoEquipamiento1 = CrearTipoEquipamientoCon(5, 4);
        var tipoEquipamiento2 = CrearTipoEquipamientoCon(3, 0);
        var tipoEquipamiento3 = CrearTipoEquipamientoCon(2, 4);
        var tipoEquipamiento4 = CrearTipoEquipamientoCon(0, 0);

        catalogoValido.AgregarTipoEquipamiento(tipoEquipamiento3);
        catalogoValido.AgregarTipoEquipamiento(tipoEquipamiento2);
        catalogoValido.AgregarTipoEquipamiento(tipoEquipamiento4);
        catalogoValido.AgregarTipoEquipamiento(tipoEquipamiento1);

        var servicioConsultaCatalogo = CrearServicio();
        var usuario = CrearUsuarioConPermisos();
        var filtro = new FiltroCatalogo{ MinimoDisponibles = MinimoBuscadoUnidadesFisicasDisponibles };

        var tiposEquipamientoConMinimoDisponible = servicioConsultaCatalogo.Consultar(usuario, catalogoValido, filtro);

        Assert.HasCount(TiposEquipamientoQueAlcanzanElMinimo, tiposEquipamientoConMinimoDisponible);
        Assert.IsTrue(
            tiposEquipamientoConMinimoDisponible.All(tipoEquipamiento => tipoEquipamiento.CantidadUnidadesEn(EstadoUnidadFisica.Disponible) >= MinimoBuscadoUnidadesFisicasDisponibles));
    }

    [TestMethod]
    public void Consultar_ConLosTresFiltros_DevuelveSoloLosQueCumplenTodos()
    {
        var catalogoValido = new Catalogo{Nombre = NombreCatalogo};
        var tipoEquipamientoA = CrearTipoEquipamientoCon(5, 4);
        var tipoEquipamientoB = CrearTipoEquipamientoCon(5, 0);
        var tipoEquipamientoC = CrearTipoEquipamientoCon(5, 0);
        var tipoEquipamientoD = CrearTipoEquipamientoCon(1, 0);

        tipoEquipamientoB.Categoria = Categoria.Audiovisual;
        tipoEquipamientoC.Discontinuar();

        catalogoValido.AgregarTipoEquipamiento(tipoEquipamientoB);
        catalogoValido.AgregarTipoEquipamiento(tipoEquipamientoC);
        catalogoValido.AgregarTipoEquipamiento(tipoEquipamientoD);
        catalogoValido.AgregarTipoEquipamiento(tipoEquipamientoA);

        var servicioConsultaCatalogo = CrearServicio();
        var usuario = CrearUsuarioConPermisos();
        var filtro = new FiltroCatalogo
        {
            Categoria = Categoria.Computacion,
            Estado = EstadoTipoEquipamiento.Activo,
            MinimoDisponibles = MinimoBuscadoUnidadesFisicasDisponibles
        };

        var tiposEquipamientoConFiltros = servicioConsultaCatalogo.Consultar(usuario, catalogoValido, filtro);

        Assert.HasCount(1, tiposEquipamientoConFiltros);
        Assert.AreSame(tipoEquipamientoA, tiposEquipamientoConFiltros[0]);
    }

    [TestMethod]
    public void Consultar_FiltroVacio_DevuelveSoloLosActivos()
    {
        var catalogo = CrearCatalogoConTiposActivosYDiscontinuados();
        var servicioConsultaCatalogo = CrearServicio();
        var usuario = CrearUsuarioConPermisos();
        var filtro = new FiltroCatalogo();

        var tiposEquipamientoConFiltroVacio = servicioConsultaCatalogo.Consultar(usuario, catalogo, filtro);

        Assert.HasCount(CantidadTiposEquipamientoEnElCatalogo, tiposEquipamientoConFiltroVacio);
    }

    [TestMethod]
    public void Consultar_FiltroNulo_LanzaFiltroNuloExcepcion()
    {
        var catalogo = new Catalogo{Nombre = NombreCatalogo};
        var servicioConsultaCatalogo = CrearServicio();
        var usuario = CrearUsuarioConPermisos();

        Assert.ThrowsExactly<FiltroNuloExcepcion>(() => servicioConsultaCatalogo.Consultar(usuario, catalogo, null!));
    }

    [TestMethod]
    public void Consultar_CatalogoNulo_LanzaCatalogoNuloExcepcion()
    {
        var servicioConsultaCatalogo = CrearServicio();
        var usuario = CrearUsuarioConPermisos();
        var filtro = new FiltroCatalogo();

        Assert.ThrowsExactly<CatalogoNuloExcepcion>(() => servicioConsultaCatalogo.Consultar(usuario, null!, filtro));
    }

    [TestMethod]
    public void Consultar_UsuarioSinPermisoDeDiscontinuados_DevuelveListaVacia()
    {
        var catalogo = new Catalogo{Nombre = NombreCatalogo};
        var tipoEquipamiento = CrearTipoEquipamientoCon(0,0);
        tipoEquipamiento.Discontinuar();
        catalogo.AgregarTipoEquipamiento(tipoEquipamiento);
        var servicioConsultaCatalogo = CrearServicio();
        var usuario = CrearUsuarioConPermisos();
        var filtro = new FiltroCatalogo{ Estado = EstadoTipoEquipamiento.Discontinuado };

        var tiposEquipamientoDiscontinuados = servicioConsultaCatalogo.Consultar(usuario, catalogo, filtro);

        Assert.IsEmpty(tiposEquipamientoDiscontinuados);
    }

    [TestMethod]
    public void ConsultarUnidadesDisponibles_TipoEquipamientoNulo_LanzaTipoEquipamientoNuloExcepcion()
    {
        var catalogo = new Catalogo{Nombre = NombreCatalogo};
        var servicioConsultaCatalogo = CrearServicioCon(catalogo);
        var usuario = CrearUsuarioConPermisos();

        Assert.ThrowsExactly<TipoEquipamientoNuloExcepcion>(() =>
            servicioConsultaCatalogo.ConsultarUnidadesDisponibles(usuario, null!));
    }

    [TestMethod]
    public void ConsultarUnidadesDisponibles_TipoConUnidadesEnVariosEstados_DevuelveSoloLasDisponibles()
    {
        var catalogo = new Catalogo{Nombre = NombreCatalogo};
        var tipoEquipamientoConVariosEstados = CrearTipoEquipamientoCon(4,5);
        catalogo.AgregarTipoEquipamiento(tipoEquipamientoConVariosEstados);
        var servicioConsultaCatalogo = CrearServicioCon(catalogo);
        var usuario = CrearUsuarioConPermisos();

        var unidadesDisponibles = servicioConsultaCatalogo.ConsultarUnidadesDisponibles(usuario, tipoEquipamientoConVariosEstados);

        Assert.HasCount(CantidadUnidadesFisicasDisponibles, unidadesDisponibles);
        Assert.IsTrue(unidadesDisponibles.All(unidad => unidad.Estado == EstadoUnidadFisica.Disponible));
    }

    [TestMethod]
    public void ConsultarUnidadesDisponibles_UsuarioSinPermisos_LanzaUsuarioNoAutorizadoExcepcion()
    {
        var catalogo = new Catalogo{Nombre = NombreCatalogo};
        var tipoEquipamientoConVariosEstados = CrearTipoEquipamientoCon(0,0);
        catalogo.AgregarTipoEquipamiento(tipoEquipamientoConVariosEstados);
        var servicioConsultaCatalogo = CrearServicioCon(catalogo);
        var usuario = CrearUsuarioSinPermisos();

        Assert.ThrowsExactly<UsuarioNoAutorizadoExcepcion>(
            () => servicioConsultaCatalogo.ConsultarUnidadesDisponibles(usuario, tipoEquipamientoConVariosEstados));
    }

    [TestMethod]
    public void ConsultarUnidadesDisponibles_UsuarioNulo_LanzaUsuarioNuloExcepcion()
    {
        var catalogo = new Catalogo{Nombre = NombreCatalogo};
        var tipoEquipamientoConVariosEstados = CrearTipoEquipamientoCon(0,0);
        catalogo.AgregarTipoEquipamiento(tipoEquipamientoConVariosEstados);
        var servicioConsultaCatalogo = CrearServicioCon(catalogo);

        Assert.ThrowsExactly<UsuarioNuloExcepcion>(
            () => servicioConsultaCatalogo.ConsultarUnidadesDisponibles(null!, tipoEquipamientoConVariosEstados));
    }
}
