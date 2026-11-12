using UCD.Dominio.Equipamiento;
using UCD.Dominio.Notificaciones;
using UCD.Dominio.Prestamos;
using UCD.Dominio.Usuarios;
using UCD.Dominio.Usuarios.Tipos;
using UCD.Persistencia.Notificaciones;

namespace UCD.Persistencia.Tests.Notificaciones;

[TestClass]
public class RepositorioNotificacionesBaseDeDatosTest
{
    private const string DescripcionDocente = "Docente de la universidad";
    private const string NombreTipoEquipamiento = "Notebook";

    private readonly DateTime fechaInicio = new(2026, 10, 5, 10, 0, 0);

    private ContextoUCD contexto = null!;
    private RepositorioNotificacionesBaseDeDatos repositorio = null!;
    private TipoEquipamiento tipoEquipamiento = null!;
    private Usuario solicitante = null!;
    private Prestamo prestamo = null!;

    [TestInitialize]
    public void Inicializar()
    {
        contexto = ContextoEnMemoria.Crear();
        repositorio = new RepositorioNotificacionesBaseDeDatos(contexto);

        var catalogo = new Catalogo { Nombre = "Electrónica" };
        tipoEquipamiento = new TipoEquipamiento
        {
            Nombre = NombreTipoEquipamiento,
            DuracionMaximaDias = 5,
            Categoria = Categoria.Computacion
        };
        catalogo.AgregarTipoEquipamiento(tipoEquipamiento);

        solicitante = CrearDocente("12345672", "juan@ucd.edu.uy");
        prestamo = CrearPrestamoDe(solicitante);
    }

    [TestCleanup]
    public void Limpiar()
    {
        contexto.Dispose();
    }

    private Usuario CrearDocente(string dni, string email)
    {
        var docente = new Docente();
        docente.ActualizarDescripcion(DescripcionDocente);
        var usuario = new Usuario(dni, "Juan", "Pérez", email, "Clave1234");
        usuario.CambiarTipo(docente);
        return usuario;
    }

    private Prestamo CrearPrestamoDe(Usuario usuario)
    {
        return new Prestamo(usuario, tipoEquipamiento, 1, fechaInicio, new CalculadoraDiasHabiles([]));
    }

    [TestMethod]
    public void ObtenerNoLeidasDe_NotificacionAgregada_LaDevuelveConSuMensaje()
    {
        repositorio.Agregar(new NotificacionAprobacion(fechaInicio, prestamo));
        contexto.ChangeTracker.Clear();

        Notificacion recuperada = repositorio.ObtenerNoLeidasDe(solicitante).Single();

        Assert.AreEqual($"Tu solicitud de {NombreTipoEquipamiento} fue aprobada", recuperada.Mensaje);
    }

    [TestMethod]
    public void ObtenerNoLeidasDe_NotificacionDeOtroUsuario_NoLaDevuelve()
    {
        repositorio.Agregar(new NotificacionAprobacion(fechaInicio, CrearPrestamoDe(CrearDocente("23456783", "ana@ucd.edu.uy"))));
        contexto.ChangeTracker.Clear();

        Assert.IsEmpty(repositorio.ObtenerNoLeidasDe(solicitante));
    }

    [TestMethod]
    public void ObtenerNoLeidasDe_NotificacionLeida_NoLaDevuelve()
    {
        var notificacion = new NotificacionAprobacion(fechaInicio, prestamo);
        notificacion.MarcarComoLeida();
        repositorio.Agregar(notificacion);
        contexto.ChangeTracker.Clear();

        Assert.IsEmpty(repositorio.ObtenerNoLeidasDe(solicitante));
    }

    [TestMethod]
    public void ExisteVencimientoSinLeer_VencimientoSinLeerDelPrestamo_DevuelveTrue()
    {
        repositorio.Agregar(new NotificacionVencimiento(fechaInicio, prestamo));
        contexto.ChangeTracker.Clear();

        Assert.IsTrue(repositorio.ExisteVencimientoSinLeer(prestamo));
    }

    [TestMethod]
    public void ExisteVencimientoSinLeer_AprobacionSinLeerDelPrestamo_DevuelveFalse()
    {
        repositorio.Agregar(new NotificacionAprobacion(fechaInicio, prestamo));
        contexto.ChangeTracker.Clear();

        Assert.IsFalse(repositorio.ExisteVencimientoSinLeer(prestamo));
    }

    [TestMethod]
    public void ExisteVencimientoSinLeer_VencimientoLeido_DevuelveFalse()
    {
        var notificacion = new NotificacionVencimiento(fechaInicio, prestamo);
        notificacion.MarcarComoLeida();
        repositorio.Agregar(notificacion);
        contexto.ChangeTracker.Clear();

        Assert.IsFalse(repositorio.ExisteVencimientoSinLeer(prestamo));
    }

    [TestMethod]
    public void ExisteVencimientoSinLeer_VencimientoDeOtroPrestamo_DevuelveFalse()
    {
        Prestamo otroPrestamo = CrearPrestamoDe(solicitante);
        repositorio.Agregar(new NotificacionVencimiento(fechaInicio, otroPrestamo));
        contexto.Add(prestamo);
        contexto.SaveChanges();
        contexto.ChangeTracker.Clear();

        Assert.IsFalse(repositorio.ExisteVencimientoSinLeer(prestamo));
    }

    [TestMethod]
    public void Actualizar_NotificacionMarcadaComoLeida_GuardaElCambio()
    {
        var notificacion = new NotificacionAprobacion(fechaInicio, prestamo);
        repositorio.Agregar(notificacion);
        notificacion.MarcarComoLeida();

        repositorio.Actualizar(notificacion);
        contexto.ChangeTracker.Clear();

        Assert.IsTrue(contexto.Notificaciones.Single().Leida);
    }

    [TestMethod]
    public void Actualizar_NotificacionDePrestamoActivoNoTrackeada_GuardaElCambio()
    {
        var unidad = new UnidadFisica("EQP-0001", "Depósito central", null);
        tipoEquipamiento.AgregarUnidadFisica(unidad);
        prestamo.AsignarUnidades([unidad]);
        var notificacion = new NotificacionVencimiento(fechaInicio, prestamo);
        repositorio.Agregar(notificacion);
        contexto.ChangeTracker.Clear();
        notificacion.MarcarComoLeida();

        repositorio.Actualizar(notificacion);
        contexto.ChangeTracker.Clear();

        Assert.IsTrue(contexto.Notificaciones.Single().Leida);
    }
}
