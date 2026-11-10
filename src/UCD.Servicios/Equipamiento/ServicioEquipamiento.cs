using UCD.Dominio.Equipamiento;
using UCD.Dominio.Usuarios;
using UCD.Dominio.Usuarios.Tipos;
using UCD.Servicios.Excepciones;

namespace UCD.Servicios.Equipamiento;

public class ServicioEquipamiento : IServicioEquipamiento
{
    private readonly IRepositorioCatalogo repositorio;

    public ServicioEquipamiento(IRepositorioCatalogo repositorio)
    {
        ValidarRepositorioNoNulo(repositorio);

        this.repositorio = repositorio;
    }

    public Catalogo ObtenerCatalogo(Usuario solicitante)
    {
        ValidarPermiso(solicitante, Permiso.GestionarUnidadesFisicas);
        return repositorio.Obtener();
    }

    public void CambiarNombreCatalogo(Usuario solicitante, string nombre)
    {
        ValidarPermiso(solicitante, Permiso.GestionarTiposEquipamiento);
        repositorio.Obtener().Nombre = nombre;
    }

    public void CambiarNombreCatalogo(Usuario solicitante, Catalogo catalogo, string nombre)
    {
        ValidarPermiso(solicitante, Permiso.GestionarTiposEquipamiento);
        ValidarNombreCatalogoDisponible(catalogo, nombre);
        catalogo.Nombre = nombre;
        repositorio.Actualizar(catalogo);
    }

    public TipoEquipamiento RegistrarTipo(Usuario solicitante, string nombre, string? descripcion,
        int duracionMaximaDias, bool aprobacionPrevia, Categoria categoria)
    {
        ValidarPermiso(solicitante, Permiso.GestionarTiposEquipamiento);
        ValidarNombreTipoDisponible(nombre, null);

        var tipo = new TipoEquipamiento
        {
            Nombre = nombre,
            Descripcion = descripcion,
            DuracionMaximaDias = duracionMaximaDias,
            AprobacionPrevia = aprobacionPrevia,
            Categoria = categoria
        };
        repositorio.Obtener().AgregarTipoEquipamiento(tipo);
        return tipo;
    }

    public TipoEquipamiento RegistrarTipo(Usuario solicitante, Catalogo catalogo, string nombre, string? descripcion,
        int duracionMaximaDias, bool aprobacionPrevia, Categoria categoria)
    {
        ValidarPermiso(solicitante, Permiso.GestionarTiposEquipamiento);

        var tipo = new TipoEquipamiento
        {
            Nombre = nombre,
            Descripcion = descripcion,
            DuracionMaximaDias = duracionMaximaDias,
            AprobacionPrevia = aprobacionPrevia,
            Categoria = categoria
        };
        catalogo.AgregarTipoEquipamiento(tipo);
        repositorio.Actualizar(catalogo);
        return tipo;
    }

    public void ModificarTipo(Usuario solicitante, TipoEquipamiento tipo, string nombre, string? descripcion,
        int duracionMaximaDias, bool aprobacionPrevia, Categoria categoria)
    {
        ValidarPermiso(solicitante, Permiso.GestionarTiposEquipamiento);
        ValidarNombreTipoDisponible(nombre, tipo);

        tipo.Nombre = nombre;
        tipo.Descripcion = descripcion;
        tipo.DuracionMaximaDias = duracionMaximaDias;
        tipo.AprobacionPrevia = aprobacionPrevia;
        tipo.Categoria = categoria;
    }

    public void ModificarTipo(Usuario solicitante, Catalogo catalogo, TipoEquipamiento tipo, string nombre,
        string? descripcion, int duracionMaximaDias, bool aprobacionPrevia, Categoria categoria)
    {
        ValidarPermiso(solicitante, Permiso.GestionarTiposEquipamiento);

        catalogo.RenombrarTipoEquipamiento(tipo, nombre);
        tipo.Descripcion = descripcion;
        tipo.DuracionMaximaDias = duracionMaximaDias;
        tipo.AprobacionPrevia = aprobacionPrevia;
        tipo.Categoria = categoria;
        repositorio.Actualizar(catalogo);
    }

    public void Discontinuar(Usuario solicitante, TipoEquipamiento tipo)
    {
        ValidarPermiso(solicitante, Permiso.GestionarTiposEquipamiento);
        tipo.Discontinuar();
    }

    public void Reactivar(Usuario solicitante, TipoEquipamiento tipo)
    {
        ValidarPermiso(solicitante, Permiso.GestionarTiposEquipamiento);
        tipo.Activar();
    }

    public IReadOnlyList<TipoEquipamiento> BuscarTipos(Usuario solicitante, string? texto, Categoria? categoria)
    {
        ValidarPermiso(solicitante, Permiso.GestionarTiposEquipamiento);
        return repositorio.Obtener().TiposEquipamiento
            .Where(tipo => CoincideTexto(tipo, texto) && CoincideCategoria(tipo, categoria))
            .ToList();
    }

    public IReadOnlyList<TipoEquipamiento> BuscarTipos(Usuario solicitante, Catalogo catalogo, string? texto,
        Categoria? categoria)
    {
        ValidarPermiso(solicitante, Permiso.GestionarTiposEquipamiento);
        return catalogo.TiposEquipamiento
            .Where(tipo => CoincideTexto(tipo, texto) && CoincideCategoria(tipo, categoria))
            .ToList();
    }

    public UnidadFisica RegistrarUnidad(Usuario solicitante, TipoEquipamiento tipo, string identificacion,
        string ubicacion, string? numeroSerie)
    {
        ValidarPermiso(solicitante, Permiso.GestionarUnidadesFisicas);
        ValidarIdentificacionDisponible(identificacion);
        ValidarNumeroSerieDisponible(numeroSerie, null);

        var unidad = new UnidadFisica(identificacion, ubicacion, numeroSerie);
        tipo.AgregarUnidadFisica(unidad);
        return unidad;
    }

    public UnidadFisica RegistrarUnidad(Usuario solicitante, Catalogo catalogo, TipoEquipamiento tipo,
        string identificacion, string ubicacion, string? numeroSerie)
    {
        ValidarPermiso(solicitante, Permiso.GestionarUnidadesFisicas);
        ValidarIdentificacionNoRegistrada(identificacion);
        ValidarNumeroSerieNoRegistrado(numeroSerie, null);

        var unidad = new UnidadFisica(identificacion, ubicacion, numeroSerie);
        tipo.AgregarUnidadFisica(unidad);
        repositorio.Actualizar(catalogo);
        return unidad;
    }

    public void ModificarUnidad(Usuario solicitante, UnidadFisica unidad, string ubicacion, string? numeroSerie,
        string? observaciones)
    {
        ValidarPermiso(solicitante, Permiso.GestionarUnidadesFisicas);
        ValidarNumeroSerieDisponible(numeroSerie, unidad);

        unidad.ActualizarUbicacion(ubicacion);
        unidad.ActualizarNumeroSerie(numeroSerie);
        unidad.ActualizarObservaciones(observaciones);
    }

    public void ModificarUnidad(Usuario solicitante, Catalogo catalogo, UnidadFisica unidad, string ubicacion,
        string? numeroSerie, string? observaciones)
    {
        ValidarPermiso(solicitante, Permiso.GestionarUnidadesFisicas);
        ValidarNumeroSerieNoRegistrado(numeroSerie, unidad);

        unidad.ActualizarUbicacion(ubicacion);
        unidad.ActualizarNumeroSerie(numeroSerie);
        unidad.ActualizarObservaciones(observaciones);
        repositorio.Actualizar(catalogo);
    }

    public void EnviarAMantenimiento(Usuario solicitante, UnidadFisica unidad)
    {
        ValidarPermiso(solicitante, Permiso.GestionarUnidadesFisicas);
        ValidarQueNoEstePrestada(unidad);
        unidad.EnviarAMantenimiento();
    }

    public void MarcarDisponible(Usuario solicitante, UnidadFisica unidad)
    {
        ValidarPermiso(solicitante, Permiso.GestionarUnidadesFisicas);
        ValidarQueNoEstePrestada(unidad);
        unidad.MarcarDisponible();
    }

    public void DarDeBaja(Usuario solicitante, UnidadFisica unidad)
    {
        ValidarPermiso(solicitante, Permiso.GestionarUnidadesFisicas);
        unidad.DarDeBaja();
    }

    private void ValidarRepositorioNoNulo(IRepositorioCatalogo repositorio)
    {
        if (repositorio is null)
        {
            throw new RepositorioNuloExcepcion("El repositorio es obligatorio");
        }
    }

    private void ValidarPermiso(Usuario solicitante, Permiso permiso)
    {
        if (solicitante is null)
        {
            throw new UsuarioNuloExcepcion("El usuario que realiza la operación es obligatorio");
        }

        if (!solicitante.TienePermiso(permiso))
        {
            throw new UsuarioNoAutorizadoExcepcion("El usuario no tiene permiso para esta operación");
        }
    }

    private void ValidarNombreCatalogoDisponible(Catalogo catalogo, string nombre)
    {
        if (!string.Equals(catalogo.Nombre, nombre, StringComparison.OrdinalIgnoreCase) &&
            repositorio.ExisteNombre(nombre))
        {
            throw new NombreCatalogoDuplicadoExcepcion("Ya existe un catálogo con ese nombre");
        }
    }

    private void ValidarQueNoEstePrestada(UnidadFisica unidad)
    {
        if (unidad.Estado == EstadoUnidadFisica.Prestada)
        {
            throw new OperacionNoPermitidaExcepcion("Una unidad prestada solo cambia de estado al registrar su devolución");
        }
    }

    private void ValidarNombreTipoDisponible(string nombre, TipoEquipamiento? tipoActual)
    {
        if (repositorio.Obtener().TiposEquipamiento.Any(tipo =>
                tipo != tipoActual && string.Equals(tipo.Nombre, nombre, StringComparison.OrdinalIgnoreCase)))
        {
            throw new NombreTipoDuplicadoExcepcion("Ya existe un tipo de equipamiento con ese nombre");
        }
    }

    private bool CoincideTexto(TipoEquipamiento tipo, string? texto)
    {
        return string.IsNullOrWhiteSpace(texto) || tipo.Nombre.Contains(texto, StringComparison.OrdinalIgnoreCase);
    }

    private bool CoincideCategoria(TipoEquipamiento tipo, Categoria? categoria)
    {
        return categoria is null || tipo.Categoria == categoria;
    }

    private void ValidarIdentificacionDisponible(string identificacion)
    {
        if (TodasLasUnidades().Any(unidad => unidad.Identificacion == identificacion))
        {
            throw new IdentificacionDuplicadaExcepcion("Ya existe una unidad con esa identificación institucional");
        }
    }

    private void ValidarIdentificacionNoRegistrada(string identificacion)
    {
        if (repositorio.ExisteIdentificacion(identificacion))
        {
            throw new IdentificacionDuplicadaExcepcion("Ya existe una unidad con esa identificación institucional");
        }
    }

    private void ValidarNumeroSerieNoRegistrado(string? numeroSerie, UnidadFisica? unidadActual)
    {
        if (!string.IsNullOrWhiteSpace(numeroSerie) && !EsSuNumeroSerie(unidadActual, numeroSerie) &&
            repositorio.ExisteNumeroSerie(numeroSerie))
        {
            throw new NumeroSerieDuplicadoExcepcion("Ya existe una unidad con ese número de serie");
        }
    }

    private bool EsSuNumeroSerie(UnidadFisica? unidad, string numeroSerie)
    {
        return unidad is not null &&
               string.Equals(unidad.NumeroSerie, numeroSerie, StringComparison.OrdinalIgnoreCase);
    }

    private void ValidarNumeroSerieDisponible(string? numeroSerie, UnidadFisica? unidadActual)
    {
        if (!string.IsNullOrWhiteSpace(numeroSerie) &&
            TodasLasUnidades().Any(unidad => unidad != unidadActual && unidad.NumeroSerie == numeroSerie))
        {
            throw new NumeroSerieDuplicadoExcepcion("Ya existe una unidad con ese número de serie");
        }
    }

    private IEnumerable<UnidadFisica> TodasLasUnidades()
    {
        return repositorio.Obtener().TiposEquipamiento.SelectMany(tipo => tipo.UnidadesFisicas);
    }
}
