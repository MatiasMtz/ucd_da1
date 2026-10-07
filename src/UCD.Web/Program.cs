using UCD.Dominio.Equipamiento;
using UCD.Persistencia.Equipamiento;
using UCD.Servicios.Equipamiento;
using UCD.Web.Components;
using UCD.Web.Datos;
using UCD.Web.Estado;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddSingleton<IRepositorioCatalogo>(
    new RepositorioCatalogoEnMemoria(new DatosIniciales().CrearCatalogo()));
builder.Services.AddScoped<IServicioConsultaCatalogo, ServicioConsultaCatalogo>();
builder.Services.AddScoped<IServicioConsultaInventario, ServicioConsultaInventario>();
builder.Services.AddScoped<EstadoSesion>();

var app = builder.Build();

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
