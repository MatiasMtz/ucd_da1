---
name: revision-pre-pr
description: Checklist de verificación antes de abrir, actualizar o mergear un pull request a develop en el proyecto UCD (Obligatorio DA1) — nombre de rama GitFlow (feature/, fix/, refactor/, chore/), commits RED/GREEN/REFACTOR, dotnet build y dotnet test, archivos que no deberían versionarse, código comentado y TODOs, tests FIRST/AAA, cobertura de lo agregado, reglas del foro y la letra del Obligatorio 2, persistencia EF (sin HasData, sin filtrar en memoria, migraciones), tarea del plan y formato de la descripción. Termina con un veredicto listo/no listo. Usar SIEMPRE antes de hacer git push de una rama o gh pr create en este repo, y cuando el usuario diga "pusheá", "abrí la PR", "mergeá", "¿está lista la rama?", "revisá la rama" o similar, o al terminar una funcionalidad o un RF en una feature branch.
---

# Revisión pre-PR — UCD

Checklist para correr sobre la rama actual antes de abrir un pull request a `develop`. Revisa proceso y evidencia (rama, commits, build, tests, archivos), no el estilo del código: para naming y convenciones de C# usar la skill `convenciones-csharp-ucd`.

Trabajar siempre contra `origin/develop` actualizado:

```bash
git fetch origin
git log --oneline origin/develop..HEAD      # commits de la rama
git diff --stat origin/develop...HEAD       # archivos tocados
```

No modificar nada durante la revisión (ni commits, ni push, ni archivos). Solo reportar.

## 1. Rama

- Sale de `develop` y apunta a `develop` (nunca a `main`, que recibe solo releases).
- Nombre con prefijo GitFlow y descripción en kebab-case, en español, sin tildes ni `ñ`:
  - `feature/rfNN-descripcion` para funcionalidad de un requerimiento (`feature/rf06-prestamos`, `feature/rf09-consulta-inventario`).
  - `feature/descripcion` para funcionalidad transversal (`feature/ui-base`).
  - `fix/descripcion`, `refactor/descripcion` para correcciones y refactors sobre `develop`.
  - `chore/descripcion` para tareas que no cambian el código de la aplicación: configuración, herramientas, skills (`chore/skills-claude`).
  - `hotfix/…` solo si corrige `main`; `release/…` solo para preparar una entrega.
- El nombre describe lo que contiene la rama: si mezcla requerimientos (por ejemplo, cambios de RF5 en una rama `rf06`), reportarlo.
- La rama está al día con `develop` o mergea sin conflictos:

```bash
git merge-tree --write-tree origin/develop HEAD >/dev/null && echo "sin conflictos" || echo "CONFLICTOS"
```

- Si hay PRs abiertas que tocan los mismos archivos (`gh pr list --base develop`), mencionarlo como riesgo de conflicto.

## 2. Commits

Convención del proyecto: mensaje en español, prefijo en mayúsculas, descripción legible en una línea.

| Prefijo | Contenido esperado | Ejemplo real |
|---|---|---|
| `RED:` | Solo tests (y el mínimo para compilar, si hace falta). El test falla. | `RED: Test de devolver un préstamo que no está activo` |
| `GREEN:` | Código de producción mínimo que hace pasar el RED anterior. | `GREEN: Solo se puede devolver un préstamo activo` |
| `REFACTOR:` | Mejora sin cambiar comportamiento; los tests siguen en verde. | `REFACTOR: Se extrae ValidarQueEsteAprobado en Entregar` |

Verificar:
- Todos los commits de la rama (salvo merges) tienen uno de los tres prefijos. Prefijos en minúscula o en inglés (`test:`, `feat:`) → **importante**: rompen la evidencia de TDD que se entrega en capturas.
- Secuencia: cada `GREEN` tiene un `RED` inmediatamente antes que prueba lo mismo; un `REFACTOR` viene después de un `GREEN`. `GREEN` sin `RED` previo → **importante**.
- El contenido coincide con el prefijo. Para cada commit:

```bash
git show --stat <sha>
```

  Un `RED` que toca código de producción más allá de una firma vacía, o un `REFACTOR` que agrega tests nuevos o cambia comportamiento → **importante**.
- Mensajes que describen el comportamiento, no el archivo (`GREEN: cambios en Prestamo.cs` → **menor**).
- Commits de merge de `develop` dentro de la rama se aceptan; no cuentan para la secuencia.
- Nada de commits de "wip", "fix", "asd" o similares → **importante** (pedir squash o reword antes de la PR, sin hacerlo).

Si el entorno lo permite, comprobar que cada RED falla y cada GREEN pasa haciendo checkout en un worktree temporal; si no, verificar al menos por el diff.

## 3. Build y tests

```bash
dotnet build UCD.sln
dotnet test UCD.sln
```

- Build con errores o tests fallando → **bloqueante**. Citar el test y el mensaje de error.
- Warnings nuevos que introduce la rama (comparar contra `develop` si hay dudas) → **importante** si son de nulabilidad o de analizadores MSTest, **menor** el resto.
- Informar el total `correctos / con errores / omitidos` tal como lo imprime `dotnet test`.
- Tests ignorados (`[Ignore]`) agregados en la rama → **importante**.

## 4. Archivos que no deberían versionarse

```bash
git diff --name-only --diff-filter=A origin/develop...HEAD
git status --short
```

Reportar cualquier archivo agregado en la rama que sea:
- Binario o artefacto de compilación: `bin/`, `obj/`, `*.dll`, `*.exe`, `*.pdb`, `TestResults/`, `*.trx`, `*.coverage`.
- Configuración local del IDE o del sistema: `.vs/`, `.idea/`, `*.user`, `*.suo`, `.DS_Store`, `.vscode/` (salvo que el equipo lo haya acordado), `.claude/settings.local.json`.
- Archivos de bloqueo o respaldo de Astah que se generan junto al `.asta` (lock y `.bak`); el `docs/DiagramaClases.asta` en sí **sí** se versiona.
- Documentos de trabajo personales: notas, borradores, preguntas del foro, exportaciones temporales. La documentación de entrega se agrega cuando el equipo lo decide, no dentro de una feature branch.
- Secretos o credenciales (`.env`, tokens) → **bloqueante**.

Si el archivo no está cubierto por `.gitignore`, indicar el patrón que habría que agregar.

## 5. Código comentado y TODOs

Revisar solo las líneas agregadas por la rama:

```bash
git diff origin/develop...HEAD -- '*.cs' '*.razor' | grep -nE '^\+.*(//|/\*)'
git diff origin/develop...HEAD | grep -niE '^\+.*(TODO|FIXME|HACK|XXX)'
```

- Código comentado (instrucciones, métodos, tests desactivados) → **importante**.
- `TODO`/`FIXME` sin resolver → **importante**; si documenta algo pendiente a propósito, debe estar como issue o en las notas del equipo, no en el código.
- `Console.WriteLine` o `Debug.WriteLine` de depuración → **importante**.
- Comentarios que explican un *por qué* no evidente se aceptan; no reportarlos.

## 6. Calidad de los tests nuevos

Revisar los tests agregados o modificados en la rama (`tests/**/*Test.cs`).

**AAA:** cada test tiene Arrange, Act y Assert identificables. El repo los separa con líneas en blanco, sin comentarios `// Arrange`; ambas formas se aceptan. Reportar:
- Varios Act en un mismo test (prueba dos comportamientos) → **importante**.
- Asserts intercalados con acciones → **importante**.
- Assert ausente, o test que solo verifica que "no lanza" sin decirlo → **importante**.
- Excepciones verificadas con `Assert.ThrowsExactly<T>(() => …)`, que es el patrón del repo; `try/catch` manual o `[ExpectedException]` → **menor**.

**FIRST:**
- **Fast:** sin `Thread.Sleep`, esperas, red ni archivos.
- **Independent:** sin estado `static` mutable compartido; cada test arma lo suyo o usa `[TestInitialize]`. El orden de ejecución no importa.
- **Repeatable:** sin `DateTime.Now`/`DateTime.Today` ni `Random` en datos que afectan el resultado; fechas fijas (`new DateTime(2026, 10, 5)`). Un test que depende del día en que se corre → **bloqueante** (falla de forma intermitente).
- **Self-validating:** el resultado lo decide un `Assert`, no una salida por consola.
- **Timely:** el test entró en un commit `RED` anterior al `GREEN` que lo hace pasar (cruza con §2).

Además:
- Nombre `Metodo_Escenario_ResultadoEsperado`.
- Un comportamiento por test.
- Dependencias de servicios reemplazadas por fakes de `tests/UCD.Servicios.Tests/Fakes/`, no por la implementación en memoria de Persistencia.

## 7. Cobertura de lo agregado

No exigir un porcentaje. Verificar que el comportamiento nuevo esté probado:
- Cada método público nuevo o modificado en `src/` tiene al menos un test que lo ejercita.
- Cada validación nueva (cada `throw`) tiene un test que provoca esa excepción concreta.
- Cada rama de un `if`/`switch` con lógica de negocio tiene un caso que la recorre.
- Los caminos felices y los límites (mínimo, máximo, justo afuera) para reglas numéricas.

Método: listar los `throw` y métodos públicos agregados (`git diff origin/develop...HEAD -- 'src/*.cs'`) y buscar el test correspondiente por nombre de excepción o método. Si hay una herramienta de cobertura configurada en el proyecto, usarla como apoyo; si no la hay, no instalar nada, hacer el mapeo manual y decirlo en el reporte.

Comportamiento nuevo sin test → **importante**; validación de regla del obligatorio sin test → **bloqueante**.

## 8. Revisión de cohesión y acoplamiento

Si la rama toca `src/UCD.Dominio`, `src/UCD.Servicios` o `src/UCD.Persistencia`:

- Correr la skill `cohesion-acoplamiento` sobre la rama.
- La descripción del PR tiene que incluir el resumen del reporte (sección "Evidencia de uso en cada pull request" de esa skill). Si falta → **importante**: la letra pide usar la skill sistemáticamente y ese resumen es la evidencia.
- Un hallazgo **alto** sin resolver ni justificar en la descripción → **importante**.

## 9. Letra, foro y plan del Obligatorio 2

Fuentes: skill `respuestas-foro` (`obligatorio-2.md` primero), `agentes/obligatorio-2.md` y `agentes/flujo-de-trabajo.md`.

**Reglas de negocio.** Para cada regla que agrega o cambia la rama (validaciones, estados, permisos, topes, qué se notifica, se registra o se exporta), buscar la respuesta del foro que la cubre y comparar.
- Contradice el foro (por ejemplo, un estado Aprobado, un paso de entrega, topes por préstamo en vez de acumulados por catálogo o un rechazo automático atribuido al Supervisor) → **bloqueante**.
- La regla solo está en la interfaz y no en el dominio o el servicio (por ejemplo, no mezclar catálogos) → **importante**.
- Implementa una decisión "a documentar" y la descripción del PR no la menciona en "Por qué" → **importante**.

**Persistencia** (si toca `src/UCD.Persistencia`, `Program.cs` o `Datos/`):

```bash
git diff origin/develop...HEAD -- 'src/*.cs' | grep -nE '^\+.*(HasData|new ContextoUCD|EnsureCreated|\.ToList\(\)|AsEnumerable\(\)|ObtenerTod[oa]s\(\))'
git diff --name-only origin/develop...HEAD -- 'src/UCD.Persistencia/Migrations/'
```

- `HasData` o datos de prueba en C# (fuera de root) → **bloqueante**: el foro lo prohíbe.
- Una consulta que trae la tabla a memoria antes de filtrar → **importante** (la rúbrica lo penaliza; ver `cohesion-acoplamiento` §7).
- Una migración de `develop` modificada o borrada → **bloqueante**. Un cambio de mapeo sin su migración → **importante**.
- Un repositorio EF nuevo sin tests con `ContextoEnMemoria` → **importante**.
- Algo único según el foro (id institucional, número de serie, nombre de catálogo) sin índice único ni validación → **importante**.

**Plan.**
- Identificar en `agentes/flujo-de-trabajo.md` la tarea que implementa la rama. Si el título o la descripción del PR no la nombra → **menor**.
- La rama toca código de una tarea de otro integrante con una PR abierta → **importante**: riesgo de pisarse. Mencionar la PR.
- Depende de una tarea que todavía no está en `develop` → informarlo como riesgo, sin prioridad.

**Interfaz** (si toca `.razor`): mensajes de error en español, confirmación visible de cada acción, límites de cada campo en su etiqueta, catálogo visible al consultar y al solicitar. Una pantalla que decide un permiso o una regla → **importante**; detalles de usabilidad → **menor**.

## 10. Descripción del PR

Formato del `AGENTS.md` raíz: "Qué hace", "Por qué" (tarea del plan, regla del foro y decisiones a documentar) y "Cohesión y acoplamiento", como en `.github/pull_request_template.md`. El check "Descripción de la PR" de GitHub Actions valida que las secciones existan y no estén vacías; esta revisión mira además que el contenido tenga sentido. Sin atribución al agente (ni `Co-Authored-By` ni firmas) en la descripción ni en los commits.
- Falta "Por qué" o el bloque de cohesión cuando aplica → **importante**.
- Hay atribución al agente → **importante**.

## Prioridad de los hallazgos

- **Bloqueante:** build roto, tests en rojo, conflictos con `develop`, secretos versionados, test no repetible, regla de negocio sin ningún test, PR apuntando a `main`, regla que contradice el foro, datos de prueba en C#, migración de `develop` modificada.
- **Importante:** commits fuera de convención o sin secuencia TDD, binarios o archivos locales versionados, código comentado, TODOs, tests que violan AAA/FIRST, comportamiento nuevo sin test.
- **Menor:** mensajes de commit poco descriptivos, warnings menores, detalles de forma en tests.

## Formato de salida

```
## Revisión pre-PR — <rama> → develop

<n> commits · build OK · tests 199 correctos / 0 con errores / 0 omitidos · sin conflictos con develop

### Bloqueante
- `<archivo de test>:<línea>` — usa `DateTime.Today` en el Arrange; el resultado depende del día. Principio: FIRST, Repeatable (§6).
  Corrección: usar una fecha fija.

### Importante
- Commit `<sha>` `GREEN: …` sin RED previo. Convención: secuencia RED→GREEN (§2).

### Menor
- ...

### Veredicto
❌ No está lista: resolver los 2 bloqueantes antes de abrir la PR.
```

Reglas del reporte:
- Cada hallazgo con `archivo:línea` o SHA corto del commit, y la regla o principio incumplido con su sección.
- Agrupar repeticiones del mismo problema en un solo hallazgo.
- Omitir las secciones vacías. Si no hay hallazgos en ninguna, decirlo explícitamente; no inventar observaciones para llenar el reporte.
- Veredicto, siempre al final y en una de estas formas:
  - `✅ Lista para PR.` (sin bloqueantes ni importantes)
  - `⚠️ Lista para PR con observaciones: <n> importantes / <n> menores.` (sin bloqueantes)
  - `❌ No está lista: <lista corta de bloqueantes>.`
