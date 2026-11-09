# AGENTS.md — UCD.Persistencia

Implementaciones de los repositorios del dominio y el contexto de Entity Framework
(`ContextoUCD`).

## Desarrollo manual: no modificar

Los repositorios con Entity Framework de **Usuario**, **Catálogo** y **Préstamo**, junto
con su configuración, su mapeo y sus migraciones, los desarrolla cada integrante a mano,
sin agentes, como exige la letra. No escribas, completes ni corrijas ese código. Si te
lo piden, solo podés explicar conceptos de Entity Framework o revisar lo que ya está
escrito.

## Reglas para el resto del proyecto

- Cada repositorio implementa una interfaz `IRepositorio*` declarada en `UCD.Dominio`
  y no agrega lógica de negocio.
- El mapeo de cada entidad va en su propia clase `IEntityTypeConfiguration<T>`.
  `ContextoUCD` las carga con `ApplyConfigurationsFromAssembly`, así que no hace falta
  registrarlas a mano.
- No uses `HasData` ni cargues datos de prueba desde el código. Los datos se entregan
  como scripts `.sql` o backups de la base.
- Las consultas filtran en la base (`Where`, `Any`, `Count` sobre el `DbSet`) y no
  traen tablas completas a memoria para filtrar después.
- Las migraciones se generan con `dotnet ef migrations add <Nombre>` y no se editan a
  mano. No borres ni reescribas migraciones que ya están en `develop`.

## Pruebas

Los tests están en `tests/UCD.Persistencia.Tests` y crean el contexto con
`ContextoEnMemoria.Crear()`, que usa una base en memoria nueva para cada test.
