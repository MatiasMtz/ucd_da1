# AGENTS.md

Instrucciones para agentes de IA que trabajan en este repositorio. Complementa al
`README.md`, que está pensado para personas.

## Proyecto

UCD es una aplicación web para gestionar los préstamos del Centro de Equipamiento de
una universidad. Es el Obligatorio 2 de Diseño de Aplicaciones 1 (Universidad ORT
Uruguay, 2026), desarrollado por un equipo de tres estudiantes. El código se evalúa
por diseño, TDD y Clean Code, no solo por funcionar.

- Lenguaje y plataforma: C# sobre .NET 8.
- Interfaz: Blazor Server.
- Pruebas: MSTest 4.0.2.
- Persistencia: Entity Framework Core 8, Code First, sobre Azure SQL Edge en Docker.

## Comandos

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

Una migración nueva se crea con
`dotnet ef migrations add <Nombre> --project src/UCD.Persistencia --startup-project src/UCD.Web`.

Antes de dar un cambio por terminado, `dotnet build` no debe tener errores ni warnings
nuevos y `dotnet test` debe pasar completo.

## Arquitectura

```
UCD.Web ──→ UCD.Servicios ──→ UCD.Dominio ←── UCD.Persistencia
```

- `UCD.Dominio`: entidades, reglas de negocio, excepciones de dominio e interfaces
  `IRepositorio*`. No depende de ningún otro proyecto.
- `UCD.Servicios`: casos de uso. Valida permisos con `Usuario.TienePermiso(Permiso)` y
  coordina dominio y repositorios. Expone interfaces `IServicio*`.
- `UCD.Persistencia`: implementaciones de los repositorios y `ContextoUCD`.
- `UCD.Web`: páginas Blazor. Solo `Program.cs` conoce las implementaciones concretas.

Dentro de cada capa, las carpetas y los namespaces se agrupan por concepto del negocio:
`Usuarios`, `Equipamiento`, `Prestamos`, `Devoluciones`, `Historial`.

Las reglas de negocio van en el dominio, no en servicios ni en páginas. Un servicio no
repite una validación que ya hace una entidad, y una página no decide permisos por su
cuenta: llama al servicio y muestra el mensaje de la excepción.

## Estilo de código

Para el detalle está la skill `convenciones-csharp-ucd`. Las reglas que más se rompen
son estas:

- Identificadores en español, del lenguaje del dominio, en ASCII: sin tildes ni `ñ`.
- Sin comentarios en el código.
- Propiedades `{ get; private set; }`. El estado se cambia con métodos de la entidad.
- Validaciones como métodos de instancia privados (`ValidarX`), ubicados debajo del
  método que los usa. Se llaman desde el constructor o desde el método que modifica.
- Errores con excepciones tipadas: `*Excepcion`, que heredan de `DominioExcepcion` o
  `ServicioExcepcion`. Nunca `Exception` ni `ArgumentException`.
- Sin clases ni métodos `static` en dominio y servicios.
- Sin `switch` sobre tipos. Se usa polimorfismo, como en la jerarquía de `TipoUsuario`.
- Números mágicos como constantes con nombre.

## Pruebas y TDD

Todo el código de dominio, servicios y persistencia se escribe con TDD, y cada paso
es un commit propio:

1. `RED:` solo tests, más el mínimo necesario para compilar. El test falla.
2. `GREEN:` el código mínimo que hace pasar ese test.
3. `REFACTOR:` mejora sin cambiar el comportamiento; los tests siguen en verde.

- No escribas código de producción sin un test que falle antes.
- Los tests se nombran `Metodo_Escenario_ResultadoEsperado`.
- Cada test tiene Arrange, Act y Assert separados por líneas en blanco, y un único
  comportamiento verificado.
- Las excepciones se verifican con `Assert.ThrowsExactly<T>(() => ...)`.
- En los tests de servicios, los repositorios se reemplazan por fakes de
  `tests/UCD.Servicios.Tests/Fakes/`.
- Las fechas son fijas (`new DateTime(2026, 10, 5)`). Nunca `DateTime.Now`; en código
  de producción, la hora se obtiene de `IReloj`.

La interfaz Blazor y la configuración no llevan TDD; esos commits usan el prefijo
`feat:` o `chore:`.

## Git

- GitFlow. Las ramas salen de `develop` y vuelven a `develop` por pull request: 
  `feature/...`, `fix/...`, `refactor/...` o `chore/...`. `main` solo recibe releases.
- Cada pull request la revisa otro integrante antes del merge. Antes de abrirla, usá
  la skill `revision-pre-pr`.
- No hagas commits, push, merges ni pull requests por tu cuenta: los hace el integrante
  responsable de la rama.

## Límites para agentes

- **Desarrollo manual:** la letra exige que cada integrante implemente a mano, sin
  agentes y con TDD, el repositorio con Entity Framework de una de estas entidades:
  Usuario, Catálogo o Préstamo. Esto incluye su configuración en `ContextoUCD`, su
  mapeo y sus migraciones. No escribas, completes ni corrijas ese código. Solo podés
  explicar conceptos o revisar si te lo piden. Lo mismo vale para el código manual de
  la entrega 1: registro (RF2), consultas al catálogo (RF5) y préstamos (RF6).
- **Datos:** no agregues datos de prueba en código C#, ni con `HasData` ni en clases de
  carga inicial. Solo el usuario administrador inicial puede crearse desde el código.
  Los datos de prueba se entregan como scripts `.sql` o backups de la base.
- **Secretos:** la cadena de conexión de `appsettings.json` es de desarrollo local. No
  agregues credenciales reales ni tokens al repositorio.
- **Reglas de negocio:** cuando la letra no es clara, consultá la skill
  `respuestas-foro`, que tiene las aclaraciones del docente. No inventes reglas; si
  sigue sin estar claro, preguntá.

## Skills del repositorio

Están en `.claude/skills/`:

- `convenciones-csharp-ucd`: naming, orden de miembros, carpetas y namespaces.
- `respuestas-foro`: aclaraciones oficiales del docente sobre la letra, organizadas
  por requerimiento.
- `revision-pre-pr`: checklist antes de abrir o mergear una pull request.
