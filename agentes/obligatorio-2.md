# Obligatorio 2: qué pide la letra y qué se evalúa

Resumen de la letra del 8/10/2026 para agentes. Entrega: **jueves 12/11/2026, 21:00** (merge a `main`, Release y Tag en GitHub; documentación en PDF por Gestión). Video: hasta el 19/11/2026. Las aclaraciones del docente están en la skill `respuestas-foro` y tienen prioridad sobre este resumen.

## Requerimientos funcionales nuevos

| Sección | Qué pide |
|---|---|
| 2.1 | Tipos de usuario con descripción (máx. 100), imagen en base64 visible siempre, máximo de unidades por catálogo y máximo de préstamos concurrentes entre todos los catálogos. Solo los modifica el Administrador. |
| 2.2 | Varios catálogos: crear, modificar y eliminar lógicamente (nombre de 3 a 80, único). Solo Administrador y Supervisor. No se elimina un catálogo con préstamos activos o en espera de aprobación. |
| 2.3 | Las consultas de catálogo, inventario y movimientos se hacen sobre un catálogo seleccionado. |
| 2.4 | El préstamo se pide eligiendo catálogo; todas sus unidades son de ese catálogo. Se controlan los topes del tipo de usuario. |
| 2.5 | Notificaciones al ingresar: aprobadas o rechazadas y préstamos vencidos sin devolver. Se marcan como leídas. |
| 2.6 | Log de auditoría para el Administrador: registros de usuarios, préstamos en todos los estados y devoluciones. Timestamp ISO-8601, usuario y acción; filtros por fechas y por usuario. |
| 2.7 | Exportar préstamos y devoluciones de un rango de fechas en CSV y XLSX (Administrador y Supervisor). |

Las funcionalidades de la primera entrega se mantienen, ajustadas a estos cambios.

## Persistencia (1.1)

- Todo se guarda en Azure SQL Edge en Docker con EF Core 8 Code First, **a medida que se opera**, no con un botón de guardar ni al cerrar.
- Dos respaldos de la base en el repositorio: vacío (solo estructura) y con datos de prueba, con sus scripts `.sql`.
- Los datos de prueba no van en el código (ni seed en C# ni `HasData`). Solo root puede crearse desde el código.
- **Puntaje mínimo:** cada integrante tiene que poder persistir al menos una entidad.

## Desarrollo manual (3)

Cada integrante implementa con TDD el repositorio EF de una entidad: Usuario (Federica), Catálogo (Matías) o Préstamo (Franco). Según el foro incluye la clase, sus tests, su `DbSet` y mapeo, y sus migraciones. El anexo lleva capturas de los commits GREEN y REFACTOR.

## Reglas claras de persistencia

Salen de la página 11 de la letra (cada autor describe su repositorio) y de la rúbrica ("el acceso a la base está bien implementado y se evitan las operaciones con grandes volúmenes de datos en memoria"). Cada repositorio EF tiene que poder justificar estos cinco puntos, así que se deciden al diseñarlo y no al escribir el documento:

| Punto de la letra | Regla del equipo |
|---|---|
| Test doubles | Los tests del repositorio usan EF Core In-Memory (`ContextoEnMemoria.Crear()`, una base nueva por test). Los tests de servicios usan los fakes de `tests/UCD.Servicios.Tests/Fakes/`. |
| Mapeo de herencia | Tabla por jerarquía (TPH) con discriminador en `TipoUsuario`, `Movimiento` y `CondicionDevolucion` (decisión del equipo). Una jerarquía nueva, como `Notificacion`, la decide y justifica su dueño. |
| Ciclo de vida del `DbContext` | `Scoped`, registrado en `Program.cs` (un contexto por circuito de Blazor). Los repositorios lo reciben por constructor y nunca hacen `new ContextoUCD`. |
| Carga de relaciones | La decide y justifica cada dueño. Lo habitual es carga anticipada (`Include`/`ThenInclude`) en cada método, solo de lo que necesita el caso de uso. |
| Métodos de recuperación | Cada método filtra en la base (`Where`, `Any`, `Count`, `FirstOrDefault` sobre el `DbSet`) y su nombre dice qué devuelve. Nada de `ObtenerTodos()` para filtrar después en el servicio, ni `ToList()` antes de filtrar. |

Además:
- Cada operación que modifica estado se guarda en ese momento (`SaveChanges`), porque la letra pide persistir durante la operativa.
- Las migraciones se generan con `dotnet ef migrations add` y no se editan a mano. Las que ya están en `develop` no se borran.
- Las restricciones de unicidad del foro (id institucional y número de serie en todo el sistema, nombre de catálogo) se validan en el dominio o el servicio **y** con un índice único en el mapeo.

## Diseño: GRASP y SOLID (1.2 y página 11)

La rúbrica evalúa que "el diseño cumple con los principios vistos en el curso". La página 11 pide, por integrante, uno de estos mecanismos:

| Mecanismo | Responsable | Qué hay que poder explicar |
|---|---|---|
| Diseño de servicios | Federica | Cuántos servicios hay y por qué; qué patrón GRASP siguen (Controlador, Fabricación Pura, Indirección); con cuántas clases de dominio, repositorios y otros servicios se acopla cada uno; justificar el acoplamiento y discutir la cohesión. |
| Control de cantidades según el tipo de usuario | Franco | GRASP y SOLID de las clases que controlan los topes (sin UI ni DTOs). |
| Exportación del histórico | Matías | Ídem para la exportación. |
| Eliminación de catálogos | Matías | Ídem para la eliminación lógica. |

Reglas que se siguen al escribir código para que eso se pueda explicar:
- **Experto:** la regla va en la clase que tiene los datos (por ejemplo, `Usuario.PuedeSolicitarUnidades`, `Prestamo.EstaVencido`).
- **Creador:** crea el objeto quien lo contiene o tiene los datos para inicializarlo.
- **Controlador:** cada `Servicio*` coordina un caso de uso: valida el permiso, delega en el dominio y guarda. No decide reglas.
- **Bajo acoplamiento e Indirección:** los servicios dependen de interfaces `IRepositorio*` e `IReloj`, nunca de clases concretas ni de Persistencia.
- **Alta cohesión y SRP:** un servicio por concepto; más de 4 dependencias en un constructor es señal de que hace demasiado.
- **Polimorfismo y OCP:** lo que varía por tipo (tipos de usuario, movimientos, notificaciones) se resuelve con subclases, no con `switch` ni `is`.
- **LSP:** una subclase no anula ni restringe lo que promete la base.
- **ISP:** las interfaces exponen solo lo que usan sus clientes.
- **DIP:** las abstracciones viven en Dominio y las implementaciones en Persistencia.

El detalle y los chequeos están en la skill `cohesion-acoplamiento`.

## Clean Code (capítulos 1 a 10 y 12)

La letra pide cumplir esos capítulos del libro de Robert C. Martin. La letra solo nombra los capítulos; las reglas de esta tabla son nuestro resumen aplicado al repo:

| Cap. | Tema | Regla en este repo |
|---|---|---|
| 1 | Código limpio | El código se lee como prosa del dominio y se deja más limpio de lo que se encontró (regla del Boy Scout). |
| 2 | Nombres con sentido | Nombres en español del dominio que revelan la intención, pronunciables y buscables. Sin abreviaturas, prefijos de tipo ni números mágicos (van como constantes con nombre). |
| 3 | Funciones | Cortas, que hagan una sola cosa y en un único nivel de abstracción. Pocos argumentos, sin argumentos booleanos que cambien el comportamiento y sin efectos secundarios ocultos. Separar comandos de consultas. |
| 4 | Comentarios | Sin comentarios: el código se explica con nombres y métodos extraídos. Nada de código comentado. |
| 5 | Formato | Orden de miembros fijo (constantes, campos, propiedades, constructores, públicos y privados debajo de quien los usa) y líneas en blanco entre bloques. Ver `convenciones-csharp-ucd`. |
| 6 | Objetos y estructuras de datos | Las entidades ocultan su estado (`private set`) y exponen comportamiento. Ley de Demeter: no encadenar navegaciones para decidir. |
| 7 | Manejo de errores | Excepciones tipadas (`*Excepcion`) en lugar de códigos de error. No se devuelve ni se pasa `null` sin validar. Mensajes en español, para el usuario. |
| 8 | Límites | El código de terceros (EF Core, la librería de XLSX) queda detrás de interfaces propias, en Persistencia o en una clase adaptadora. |
| 9 | Pruebas unitarias | TDD con sus tres leyes, tests limpios, un concepto por test y FIRST. Ver `tests/AGENTS.md`. |
| 10 | Clases | Clases pequeñas con una sola responsabilidad, alta cohesión y dependencias a abstracciones. |
| 12 | Emergencia | Las cuatro reglas del diseño simple, en orden: pasa todos los tests, sin duplicación, expresa la intención y tiene el mínimo de clases y métodos. |

## Calidad, pruebas y versionado

- GitFlow, Clean Code y TDD. Lo que se hace con agentes también sigue el ciclo de TDD.
- Tests FIRST; para la base se usa EF Core In-Memory, y la aplicación real corre contra Docker.
- Cobertura con JetBrains dotCover, abierta por clase. Lo que no llegue al 90 % de líneas lleva un análisis.

## IA generativa (4)

- Al menos una skill nueva de cohesión y acoplamiento, usada **sistemáticamente** (el resumen va en cada PR).
- Archivos de instrucciones según https://agents.md/ (este `AGENTS.md` y los de cada carpeta). En la documentación hay que justificar qué se incluyó.
- Probar las skills nuevas en un proyecto aparte antes de usarlas en el repo.
- Todos los integrantes tienen que poder explicar el código y las decisiones; no conocerlos afecta la nota individual.

## Usabilidad (6)

Heurísticas de Nielsen: estado visible del sistema, lenguaje del usuario, control y salida, consistencia, prevención de errores, reconocer antes que recordar, mensajes de error claros y confirmación de cada acción. La imagen del tipo de usuario se ve siempre y el catálogo se ve claro al solicitar.

## Datos de prueba mínimos

- Usuarios: root y un administrador; un supervisor y un funcionario del centro; dos estudiantes y dos docentes; una cuenta por cada uno de los seis tipos y una desactivada (para el video).
- Dos catálogos, cada uno con al menos 4 tipos y al menos 6 unidades por tipo.
- Un estudiante con un préstamo en cada estado (Solicitado, Rechazado, Activo, Devuelto) y sus movimientos.
- Los logs de las operaciones realizadas y notificaciones preparadas para el video.

## Documentación (PDF, máx. 15 páginas sin anexos)

Carátula con el link al repo; descripción y bugs conocidos; diagramas de paquetes y análisis de modificabilidad; diagrama de clases del dominio; diagramas de clases y secuencia de RF2, RF5 y RF6 (los hace el autor); mecanismos; descripción de cada repositorio EF; cobertura; dependencias externas con su versión; uso de IA y skills; instalación (ejecutables, cadena de conexión, scripts y usuario inicial). La documentación **no** va en el repositorio.

## Rúbrica (25 puntos, mínimo 7)

| Criterio | Pts. | Qué mira |
|---|---|---|
| Funcionalidad | — | La que falte resta puntos. |
| Diseño y documentación | 9 | Documento completo, notación UML correcta, mecanismos claros, código coherente con el documento, principios del curso. |
| Código y metodología | 6 | Clean Code, TDD visible en los commits, GitFlow, acceso a la base sin cargas masivas en memoria, entidades persistidas. |
| IA generativa | 4 | Uso sistemático de skills y archivos de instrucciones. |
| Usabilidad | 3 | Heurísticas aplicadas. |
| Video | 3 | Toda la funcionalidad, narrado, 15 minutos como máximo. |
