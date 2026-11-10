# AGENTS.md

Instrucciones para agentes de IA que trabajan en este repositorio. El `README.md` está pensado para personas; este archivo reúne lo que un agente necesita para trabajar y dice qué leer en cada caso.

## Qué leer antes de trabajar

| Cuándo | Leé |
|---|---|
| Siempre | Este archivo y el `AGENTS.md` más cercano al archivo que vas a tocar. |
| Antes de implementar o testear una regla de negocio | La skill `respuestas-foro` (foro del Obligatorio 2 primero, después el del 1). |
| Antes de empezar una tarea o tocar código de otro | `agentes/flujo-de-trabajo.md`: dueños, dependencias, decisiones y preguntas abiertas. |
| Al diseñar, persistir o revisar contra la rúbrica | `agentes/obligatorio-2.md`: qué pide la letra, reglas de persistencia, GRASP y SOLID, Clean Code y rúbrica. |
| Al escribir o renombrar un `.cs` | La skill `convenciones-csharp-ucd`. |
| Al terminar un GREEN y antes de un REFACTOR | La skill `cohesion-acoplamiento`. |
| Antes de push o de abrir o actualizar una PR | La skill `revision-pre-pr`. |

Los `AGENTS.md` de cada carpeta:

| Archivo | Alcance |
|---|---|
| `src/UCD.Dominio/AGENTS.md` | Entidades, reglas de negocio, excepciones e interfaces de repositorio. |
| `src/UCD.Servicios/AGENTS.md` | Casos de uso, permisos y uso de `IReloj`. |
| `src/UCD.Persistencia/AGENTS.md` | `ContextoUCD`, mapeos, repositorios EF y migraciones. |
| `src/UCD.Web/AGENTS.md` | Blazor, composición en `Program.cs` y usabilidad. |
| `tests/AGENTS.md` | Cómo se escriben los tests y TDD. |

Cuando dos archivos chocan, rige el `AGENTS.md` más cercano en el árbol. En reglas de negocio, el foro gana sobre la letra.

## Descripción del proyecto

UCD es una aplicación web para gestionar los préstamos del Centro de Equipamiento de una universidad. Es el Obligatorio 2 de Diseño de Aplicaciones 1 (Universidad ORT Uruguay, 2026), de un equipo de tres: Federica, Matías y Franco. El código se evalúa por diseño, TDD, Clean Code y acceso a la base, no solo por funcionar. Entrega: jueves 12/11/2026 a las 21:00.

- Lenguaje y plataforma: C# sobre .NET 8.
- Interfaz: Blazor Server.
- Pruebas: MSTest 4.0.2, con EF Core In-Memory para los repositorios.
- Persistencia: Entity Framework Core 8, Code First, sobre Azure SQL Edge en Docker.

```
UCD.Web ──→ UCD.Servicios ──→ UCD.Dominio ←── UCD.Persistencia
```

Dentro de cada capa, las carpetas y los namespaces se agrupan por concepto del negocio: `Usuarios`, `Equipamiento`, `Prestamos`, `Devoluciones`, `Historial`, `Notificaciones`, `Auditoria`.

## Comandos de compilación y pruebas

```bash
dotnet build UCD.sln
dotnet test UCD.sln
dotnet run --project src/UCD.Web
```

Base de datos local:

```bash
docker compose up -d
dotnet tool restore
dotnet ef database update --project src/UCD.Persistencia --startup-project src/UCD.Web
```

Antes de dar un cambio por terminado, `dotnet build` no debe tener errores ni warnings nuevos y `dotnet test` debe pasar completo.

## Reglas que no se negocian

Diseño (detalle en `agentes/obligatorio-2.md` y `cohesion-acoplamiento`):
- Respetá la dirección de las capas. Dominio no conoce a nadie; los servicios dependen de interfaces; la Web solo usa `IServicio*`.
- Cada regla va en su Experto. Lo que varía por tipo se resuelve con polimorfismo, nunca con `switch`, `is` ni `GetType()`.
- Sin clases ni métodos `static` en dominio y servicios.

Estilo (detalle en `convenciones-csharp-ucd`; Clean Code, capítulos 1 a 10 y 12):
- Identificadores en español del dominio, en ASCII: sin tildes ni `ñ`.
- Sin comentarios ni código comentado.
- Propiedades `{ get; private set; }`. El estado se cambia con métodos de la entidad.
- Validaciones como métodos privados `ValidarX`, debajo del método que los usa.
- Errores con excepciones tipadas (`*Excepcion`), nunca `Exception` ni `ArgumentException`.
- Números mágicos como constantes con nombre.

Persistencia (detalle en `src/UCD.Persistencia/AGENTS.md`):
- Se guarda en la base durante la operativa, no al final.
- Las consultas filtran en la base. Nunca se trae una tabla a memoria para filtrar después.
- Sin datos de prueba en C# (ni `HasData` ni clases de carga). Solo root se crea desde el código.

## TDD

Todo el código de dominio, servicios y persistencia se escribe con TDD, también el que se hace con agentes, y cada paso es un commit propio:

1. `RED:` solo tests, más el mínimo necesario para compilar. El test falla.
2. `GREEN:` el código mínimo que hace pasar ese test.
3. `REFACTOR:` mejora sin cambiar el comportamiento; los tests siguen en verde.

No escribas código de producción sin un test que falle antes. La interfaz Blazor y la configuración no llevan TDD: usan `feat:` o `chore:`. El anexo de la documentación lleva capturas de los commits GREEN y REFACTOR, así que los mensajes tienen que describir el comportamiento.

## Commits y pull requests

- GitFlow. Las ramas salen de `develop` y vuelven a `develop` por PR: `feature/...`, `fix/...`, `refactor/...` o `chore/...`. `main` solo recibe la release final.
- Los commits los hace el agente solo si el integrante responsable de la rama lo pidió. Push, merge y apertura de PR, solo con su confirmación explícita.
- Ni `git commit -a` ni `git add .`: agregá cada archivo con su ruta. No uses `git stash` sin nombre.
- Sin atribución al agente en commits ni PRs (ni `Co-Authored-By` ni firmas). El uso de IA se documenta en el PDF.
- Cada PR la revisa otro integrante. Antes de abrirla, corré `revision-pre-pr`.
- Descripción de la PR, con la plantilla `.github/pull_request_template.md`. El check "Descripción de la PR" falla si falta "Qué hace" o "Por qué", o si falta "Cohesión y acoplamiento" cuando la PR toca Dominio, Servicios o Persistencia. Con `gh pr create --body` la plantilla no se carga: escribí las secciones igual.

  ```
  ## Qué hace
  <cambios, por capa>

  ## Por qué
  <tarea del plan (FRn, MAn, FEn), regla del foro que aplica y decisiones a documentar>

  ### Cohesión y acoplamiento
  Skill cohesion-acoplamiento sobre la rama: <n> altos, <n> medios, <n> bajos.
  - <hallazgo resuelto en REFACTOR <sha>, o "pendiente: <motivo>">
  ```

## Consideraciones de seguridad

- La cadena de conexión de `appsettings.json` y la contraseña de `docker-compose.yml` son de desarrollo local. No agregues credenciales reales, tokens ni archivos `.env`.
- Los datos de prueba se entregan como scripts `.sql` y respaldos de la base (vacío y con datos), en el repositorio.
- Probá las skills nuevas en un proyecto aparte antes de usarlas en este repositorio.
- La documentación de entrega (PDF) no se versiona. Tampoco `docs/notas-diseno.txt`, `docs/preguntas-foro.txt` ni `DiagramaClases.asta`.

## Reglas de negocio

Cuando la letra no es clara, consultá `respuestas-foro`. No inventes reglas; si sigue sin estar claro, revisá las preguntas abiertas de `agentes/flujo-de-trabajo.md` y preguntá. Si una decisión queda a criterio del equipo, proponé opciones y anotala para documentar.

## Skills del repositorio

Están en `.claude/skills/`:

- `respuestas-foro`: aclaraciones del docente de los dos obligatorios (`obligatorio-2.md` y `obligatorio-1.md`).
- `convenciones-csharp-ucd`: naming, orden de miembros, carpetas y namespaces.
- `cohesion-acoplamiento`: analiza la cohesión y el acoplamiento con su principio (GRASP, SOLID, Demeter, capas, consultas a la base). Por defecto solo reporta. Su resumen va en cada PR que toque dominio, servicios o persistencia: es la evidencia de uso sistemático que pide la letra.
- `revision-pre-pr`: checklist antes de abrir o mergear una PR (proceso, tests, cohesión, foro, persistencia y plan).
