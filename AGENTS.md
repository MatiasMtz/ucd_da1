# AGENTS.md

Instrucciones para agentes de IA que trabajan en este repositorio. El `README.md` está
pensado para personas; este archivo reúne lo que un agente necesita para trabajar.

Cada proyecto de `src/` y la carpeta `tests/` tienen su propio `AGENTS.md` con
instrucciones específicas. Cuando trabajes en un archivo, rige el `AGENTS.md` más
cercano en el árbol de carpetas; este archivo aplica a todo lo demás.

## Descripción del proyecto

UCD es una aplicación web para gestionar los préstamos del Centro de Equipamiento de
una universidad. Es el Obligatorio 2 de Diseño de Aplicaciones 1 (Universidad ORT
Uruguay, 2026), desarrollado por un equipo de tres estudiantes. El código se evalúa
por diseño, TDD y Clean Code, no solo por funcionar.

- Lenguaje y plataforma: C# sobre .NET 8.
- Interfaz: Blazor Server.
- Pruebas: MSTest 4.0.2.
- Persistencia: Entity Framework Core 8, Code First, sobre Azure SQL Edge en Docker.

```
UCD.Web ──→ UCD.Servicios ──→ UCD.Dominio ←── UCD.Persistencia
```

Dentro de cada capa, las carpetas y los namespaces se agrupan por concepto del negocio:
`Usuarios`, `Equipamiento`, `Prestamos`, `Devoluciones`, `Historial`.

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

Antes de dar un cambio por terminado, `dotnet build` no debe tener errores ni warnings
nuevos y `dotnet test` debe pasar completo.

## Guía de estilo

Para el detalle está la skill `convenciones-csharp-ucd`. Las reglas que más se rompen
son estas:

- Identificadores en español, del lenguaje del dominio, en ASCII: sin tildes ni `ñ`.
- Sin comentarios en el código.
- Propiedades `{ get; private set; }`. El estado se cambia con métodos de la entidad.
- Validaciones como métodos de instancia privados (`ValidarX`), ubicados debajo del
  método que los usa.
- Errores con excepciones tipadas (`*Excepcion`). Nunca `Exception` ni
  `ArgumentException`.
- Sin clases ni métodos `static` en dominio y servicios.
- Sin `switch` sobre tipos: se usa polimorfismo.
- Números mágicos como constantes con nombre.

## Instrucciones de prueba

Todo el código de dominio, servicios y persistencia se escribe con TDD, y cada paso es
un commit propio:

1. `RED:` solo tests, más el mínimo necesario para compilar. El test falla.
2. `GREEN:` el código mínimo que hace pasar ese test.
3. `REFACTOR:` mejora sin cambiar el comportamiento; los tests siguen en verde.

No escribas código de producción sin un test que falle antes. La interfaz Blazor y la
configuración no llevan TDD; esos commits usan el prefijo `feat:` o `chore:`. El detalle
de cómo se escriben los tests está en `tests/AGENTS.md`.

## Commits y pull requests

- GitFlow. Las ramas salen de `develop` y vuelven a `develop` por pull request:
  `feature/...`, `fix/...`, `refactor/...` o `chore/...`. `main` solo recibe releases.
- Cada pull request la revisa otro integrante antes del merge. Antes de abrirla, usá
  la skill `revision-pre-pr`.
- No hagas commits, push, merges ni pull requests por tu cuenta: los hace el integrante
  responsable de la rama.

## Desarrollo manual

La letra exige que cada integrante implemente a mano, sin agentes y con TDD, el
repositorio con Entity Framework de una de estas entidades: Usuario, Catálogo o
Préstamo. Esto incluye su configuración, su mapeo y sus migraciones. No escribas,
completes ni corrijas ese código: solo podés explicar conceptos o revisar si te lo
piden. Lo mismo vale para el código manual de la entrega 1: registro (RF2), consultas
al catálogo (RF5) y préstamos (RF6).

## Consideraciones de seguridad

- La cadena de conexión de `appsettings.json` y la contraseña de `docker-compose.yml`
  son de desarrollo local. No agregues credenciales reales, tokens ni archivos `.env`.
- No agregues datos de prueba en código C#, ni con `HasData` ni en clases de carga
  inicial. Solo el usuario administrador inicial puede crearse desde el código. Los
  datos de prueba se entregan como scripts `.sql` o backups de la base.
- Probá las skills nuevas en un proyecto aparte antes de usarlas en este repositorio.

## Reglas de negocio

Cuando la letra no es clara, consultá la skill `respuestas-foro`, que tiene las
aclaraciones del docente. No inventes reglas; si sigue sin estar claro, preguntá.

## Skills del repositorio

Están en `.claude/skills/`:

- `convenciones-csharp-ucd`: naming, orden de miembros, carpetas y namespaces.
- `respuestas-foro`: aclaraciones oficiales del docente sobre la letra, organizadas
  por requerimiento.
- `revision-pre-pr`: checklist antes de abrir o mergear una pull request.
- `cohesion-acoplamiento`: analiza la cohesión y el acoplamiento de una clase, carpeta o
  rama y reporta los hallazgos con su principio. Por defecto solo reporta. Usala antes de
  cada `REFACTOR:` y antes de abrir una pull request que toque dominio, servicios o
  persistencia, y pegá el resumen del reporte en la descripción de la pull request.
