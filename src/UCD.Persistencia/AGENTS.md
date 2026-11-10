# AGENTS.md — UCD.Persistencia

Implementaciones de los repositorios del dominio y el contexto de Entity Framework (`ContextoUCD`). Las reglas completas de persistencia están en `agentes/obligatorio-2.md`, sección "Reglas claras de persistencia".

## Repositorios con Entity Framework

Los repositorios de Usuario (Federica), Catálogo (Matías) y Préstamo (Franco) son la parte de desarrollo manual de cada integrante. Incluyen la clase, sus tests, su `DbSet`, su mapeo y sus migraciones. Las decisiones de diseño de cada uno las toma su dueño.

Cada repositorio EF tiene que poder justificar, para la documentación:
- qué test doubles usan sus tests;
- qué estrategia de herencia mapea, si aplica (el equipo usa TPH);
- el ciclo de vida del `DbContext` (`Scoped`);
- cómo carga las relaciones;
- qué devuelve cada método de recuperación.

## Reglas

- Cada repositorio implementa una interfaz `IRepositorio*` declarada en `UCD.Dominio`, recibe `ContextoUCD` por constructor y no tiene lógica de negocio.
- El mapeo de cada entidad va en su propia clase `IEntityTypeConfiguration<T>`. `ContextoUCD` las carga con `ApplyConfigurationsFromAssembly`, así que no hace falta registrarlas a mano.
- Las consultas filtran en la base (`Where`, `Any`, `Count`, `FirstOrDefault` sobre el `DbSet`), con `Include` solo de lo necesario. No uses `ToList()` ni `AsEnumerable()` antes de filtrar, ni expongas un `ObtenerTodos()` para que el servicio filtre.
- Cada operación que modifica estado se guarda en ese momento con `SaveChanges`.
- Lo que el foro pide único (id institucional y número de serie en todo el sistema, nombre de catálogo activo) también lleva índice único en el mapeo.
- No uses `HasData` ni cargues datos de prueba desde el código. Los datos se entregan como scripts `.sql` y respaldos (vacío y con datos) en el repositorio.
- Las migraciones se generan con `dotnet ef migrations add <Nombre>` y no se editan a mano. No borres ni reescribas migraciones que ya están en `develop`.
- Los repositorios en memoria siguen solo hasta que su versión EF esté conectada en `Program.cs`.

## Pruebas

Los tests están en `tests/UCD.Persistencia.Tests` y crean el contexto con `ContextoEnMemoria.Crear()`, que usa una base en memoria nueva para cada test. Cada método de consulta tiene un test que prueba que filtra, no solo que devuelve algo.
