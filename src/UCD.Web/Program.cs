using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using UCD.Dominio.Auditoria;
using UCD.Dominio.Devoluciones;
using UCD.Dominio.Equipamiento;
using UCD.Dominio.Historial;
using UCD.Dominio.Notificaciones;
using UCD.Dominio.Usuarios;
using UCD.Dominio.Usuarios.Tipos;
using UCD.Dominio.Prestamos;
using UCD.Persistencia;
using UCD.Persistencia.Auditoria;
using UCD.Persistencia.Devoluciones;
using UCD.Persistencia.Equipamiento;
using UCD.Servicios.Exportacion;
using UCD.Persistencia.Historial;
using UCD.Persistencia.Notificaciones;
using UCD.Persistencia.Prestamos;
using UCD.Persistencia.Usuarios;
using UCD.Servicios.Auditoria;
using UCD.Servicios.Devoluciones;
using UCD.Servicios.Equipamiento;
using UCD.Servicios.Historial;
using UCD.Servicios.Notificaciones;
using UCD.Servicios.Prestamos;
using UCD.Servicios.Tiempo;
using UCD.Servicios.Usuarios;
using UCD.Web.Components;
using UCD.Web.Estado;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddDbContext<ContextoUCD>(opciones =>
    opciones.UseSqlServer(builder.Configuration.GetConnectionString("UCD")));

builder.Services.AddScoped<IRepositorioCatalogo, RepositorioCatalogoBaseDeDatos>();
builder.Services.AddScoped<IRepositorioTiposUsuario, RepositorioTiposUsuarioBaseDeDatos>();
builder.Services.AddScoped<IRepositorioUsuarios, RepositorioUsuariosBaseDeDatos>();
builder.Services.AddScoped<IServicioCatalogos, ServicioCatalogos>();
builder.Services.AddScoped<IServicioConsultaCatalogo, ServicioConsultaCatalogo>();
builder.Services.AddScoped<IServicioConsultaInventario, ServicioConsultaInventario>();
builder.Services.AddScoped<IServicioEquipamiento, ServicioEquipamiento>();
builder.Services.AddScoped<IServicioAutenticacion, ServicioAutenticacion>();
builder.Services.AddScoped<IServicioRegistro, ServicioRegistro>();
builder.Services.AddScoped<IServicioUsuarios, ServicioUsuarios>();
builder.Services.AddScoped<IServicioTiposUsuario, ServicioTiposUsuario>();
builder.Services.AddScoped<IServicioUsuarioRoot, ServicioUsuarioRoot>();
builder.Services.AddScoped<IRepositorioPrestamos, RepositorioPrestamosBaseDeDatos>();
builder.Services.AddSingleton(new CalculadoraDiasHabiles(
[
    new DateTime(2000, 1, 1),
    new DateTime(2000, 5, 1),
    new DateTime(2000, 7, 18),
    new DateTime(2000, 8, 25),
    new DateTime(2000, 12, 25)
]));
builder.Services.AddSingleton<IReloj, RelojSistema>();
builder.Services.AddScoped<IServicioPrestamos, ServicioPrestamos>();
builder.Services.AddScoped<IServicioConsultaPrestamos, ServicioConsultaPrestamos>();
builder.Services.AddScoped<IRepositorioDevoluciones, RepositorioDevolucionesBaseDeDatos>();
builder.Services.AddScoped<IServicioDevoluciones, ServicioDevoluciones>();
builder.Services.AddScoped<IRepositorioMovimientos, RepositorioMovimientosBaseDeDatos>();
builder.Services.AddScoped<IServicioHistorial, ServicioHistorial>();
builder.Services.AddScoped<IGeneradorArchivos, GeneradorCsv>();
builder.Services.AddScoped<IGeneradorArchivos, GeneradorXlsx>();
builder.Services.AddScoped<IServicioExportacion, ServicioExportacion>();
builder.Services.AddScoped<IRepositorioNotificaciones, RepositorioNotificacionesBaseDeDatos>();
builder.Services.AddScoped<IServicioNotificaciones, ServicioNotificaciones>();
builder.Services.AddScoped<IRepositorioAuditoria, RepositorioAuditoriaBaseDeDatos>();
builder.Services.AddScoped<IServicioAuditoria, ServicioAuditoria>();
builder.Services.AddScoped<IServicioConsultaAuditoria, ServicioAuditoria>();
builder.Services.AddScoped<EstadoSesion>();

var app = builder.Build();

PrepararBaseDeDatos(app);

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();

static void PrepararBaseDeDatos(WebApplication app)
{
    using var alcance = app.Services.CreateScope();
    try
    {
        alcance.ServiceProvider.GetRequiredService<ContextoUCD>().Database.Migrate();
        alcance.ServiceProvider.GetRequiredService<IServicioUsuarioRoot>().CrearSiFalta();
    }
    catch (Exception excepcion) when (excepcion is DbException || excepcion.InnerException is DbException)
    {
        app.Logger.LogError(excepcion,
            "No se pudo preparar la base de datos. Revisá que el contenedor esté levantado (docker compose up -d) y reiniciá la aplicación.");
    }
}
