# AGENTS.md — UCD.Web

Interfaz Blazor Server y composición de dependencias.

## Reglas

- Las páginas (`Components/Pages/`) solo usan interfaces `IServicio*`. No acceden a
  repositorios ni a `ContextoUCD`, y no contienen reglas de negocio.
- Las páginas no deciden permisos. Llaman al servicio con `Sesion.UsuarioActual` como
  solicitante y muestran el mensaje de `DominioExcepcion` o `ServicioExcepcion`.
- El menú (`Components/Layout/NavMenu.razor`) muestra cada opción solo si
  `Sesion.Puede(Permiso.X)`. Es una ayuda de usabilidad; la autorización real la hace
  el servicio.
- `Program.cs` es el único lugar donde se eligen las implementaciones concretas:
  el contexto y los repositorios EF como `Scoped`, los servicios como `Scoped`. Al
  arrancar se aplican las migraciones pendientes y `IServicioUsuarioRoot` crea el root
  si falta.
- El root es el único dato que sale del código (`ServicioUsuarioRoot`). Los datos de
  prueba se cargan desde scripts `.sql` o backups.
- Lo que una página no maneja (por ejemplo, la base caída) lo muestra el
  `ErrorBoundary` de `MainLayout`, con un mensaje claro y la opción de recargar.
- Seguí las heurísticas de Nielsen que pide la letra: mensajes de error en español y
  comprensibles, confirmación visible de cada acción y etiquetas que indiquen los
  límites de cada campo.
- La imagen del tipo de usuario se ve en todo momento, el catálogo seleccionado se
  ve claro al consultar y al solicitar, y las notificaciones se muestran al ingresar.

## Pruebas

La interfaz no lleva TDD. Después de un cambio, levantá la aplicación con
`dotnet run --project src/UCD.Web` y probá el flujo en el navegador. Los commits de
interfaz usan el prefijo `feat:`.
