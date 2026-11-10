---
name: cohesion-acoplamiento
description: Analiza la cohesión y el acoplamiento de las clases C# del proyecto UCD (Obligatorio DA1, .NET 8) y propone mejoras con su principio (SRP, Experto, DIP, OCP, LSP, ISP, Ley de Demeter, dirección de capas Web → Servicios → Dominio ← Persistencia). Por defecto SOLO REPORTA hallazgos con archivo:línea, principio y corrección propuesta; aplica un refactor únicamente si el usuario lo pide de forma explícita, como commit REFACTOR con los tests en verde. Usar SIEMPRE que se pida revisar el diseño, la cohesión, el acoplamiento, las dependencias o las responsabilidades de una clase, servicio, carpeta, rama o PR; cuando se pregunte "¿esto está bien diseñado?", "¿dónde va esta lógica?", "¿esta clase hace demasiado?" o "¿cómo desacoplo esto?"; al terminar un ciclo GREEN, antes de decidir el REFACTOR; y antes de abrir una PR con código de dominio o servicios. No cubre naming ni estilo (ver convenciones-csharp-ucd) ni el checklist de proceso de PR (ver revision-pre-pr).
---

# Cohesión y acoplamiento — UCD

Revisa el diseño de las clases: si cada una tiene una sola responsabilidad bien ubicada (cohesión) y si depende de lo mínimo necesario, a través de abstracciones (acoplamiento). No revisa naming ni formato.

## Modo de trabajo

**Por defecto, solo reportar.** No modificar archivos, no hacer commits.

Aplicar un refactor solo si el usuario lo pide explícitamente ("aplicalo", "hacé el refactor", "corregí el hallazgo 2"). En ese caso:

1. Aplicar solo los hallazgos pedidos, de a uno.
2. No cambiar comportamiento: no agregar tests ni funcionalidad. Si el cambio necesita un test nuevo, no es un refactor: proponer un ciclo RED → GREEN y detenerse.
3. Correr `dotnet test UCD.sln`. Si algo falla, revertir el cambio y reportarlo.
4. Proponer el mensaje `REFACTOR: <qué se extrajo o movió>`. El commit lo hace el integrante, no el agente.

**Nunca modificar**, ni siquiera si se pide: el código de desarrollo manual (repositorios EF de Usuario, Catálogo y Préstamo, con su configuración, mapeo y migraciones; RF2, RF5 y RF6 de la entrega 1). Sobre ese código solo se reporta, y se aclara que el cambio lo tiene que hacer su autor.

## Alcance

Según lo que pida el usuario:

- Una clase o archivo: analizarlo junto con las clases que usa y las que lo usan.
- Una carpeta o capa: todos los `.cs` y `.razor` de `src/` en esa ruta.
- Una rama o PR: los archivos de `src/` cambiados respecto de develop.

```bash
git diff --name-only origin/develop...HEAD -- 'src/*.cs' 'src/*.razor'
```

Los tests no se analizan como diseño, pero sirven de evidencia: un test que necesita mucho Arrange suele indicar una clase con demasiadas dependencias.

## Qué revisar

### 1. Dirección de las capas (acoplamiento entre proyectos)

```
UCD.Web ──→ UCD.Servicios ──→ UCD.Dominio ←── UCD.Persistencia
```

```bash
grep -rn "using UCD\.\(Servicios\|Persistencia\|Web\)" src/UCD.Dominio --include=*.cs
grep -rn "using UCD\.\(Persistencia\|Web\)" src/UCD.Servicios --include=*.cs
grep -rn "using UCD\.Persistencia\|ContextoUCD\|IRepositorio" src/UCD.Web/Components --include=*.razor
grep -rn "using Microsoft.EntityFrameworkCore" src/UCD.Dominio src/UCD.Servicios --include=*.cs
```

- Dominio que referencia otra capa o EF → **alto**. Principio: DIP.
- Servicio que referencia Persistencia → **alto**. Principio: DIP.
- Página Blazor que usa repositorios o el contexto en vez de un servicio → **alto**. Principio: capas.
- `UCD.Web` solo puede conocer implementaciones concretas en `Program.cs` y `Datos/`.

### 2. Dependencias a clases concretas

- Un servicio que recibe o crea (`new`) un repositorio, un servicio o un reloj concreto en vez de su interfaz → **alto**. Principio: DIP.
- `new` de entidades de dominio dentro de un servicio está bien (Creador).
- Constructores con más de 4 dependencias → **medio**: la clase probablemente tiene más de una responsabilidad. Principio: SRP.
- Uso de `DateTime.Now` o `DateTime.Today` fuera de la implementación de `IReloj` → **medio**: dependencia oculta del sistema.

```bash
grep -rn "DateTime\.\(Now\|Today\)" src --include=*.cs
grep -rn "new \(Repositorio\|Servicio\|Reloj\)[A-Za-z]*(" src/UCD.Servicios src/UCD.Web/Components --include=*.cs --include=*.razor | grep -v "Excepcion("
```

### 3. Reglas de negocio fuera del Experto (cohesión)

- Un servicio con `if` que valida datos de una entidad (largos, rangos, estados, formatos) en vez de pedírselo a la entidad → **alto**. Principio: Experto en información. La regla va en la entidad que tiene los datos.
- Una página Blazor que decide reglas de negocio o permisos por su cuenta → **alto**.
- Validaciones duplicadas en dos clases → **medio**. Indicar cuál es el Experto y dónde debería quedar una sola vez.
- Un método que usa más propiedades de otro objeto que de su propia clase (Feature Envy) → **medio**: proponer moverlo a esa clase.

### 4. Preguntar por el tipo en vez de usar polimorfismo

```bash
grep -rn " is \(Administrador\|Supervisor\|Docente\|Estudiante\|FuncionarioCentroEquipamiento\|SinPermisos\)\b\|GetType() ==\|switch" src/UCD.Dominio src/UCD.Servicios --include=*.cs
```

- `is TipoConcreto`, `GetType() ==` o `switch` sobre un tipo o un enum para decidir un comportamiento → **alto**. Principio: OCP y polimorfismo. Proponer un método en la clase base que cada subtipo redefine, o una consulta como `TienePermiso(Permiso)`.
- En `UCD.Web`, un `switch` para elegir un ícono o un texto es presentación y se acepta.

### 5. Ley de Demeter

- Cadenas que navegan la estructura de otros objetos para tomar decisiones (`prestamo.Solicitante.Tipo.MaxPrestamosConcurrentes > ...`) → **medio**. Proponer que el objeto intermedio responda la pregunta (`prestamo.Solicitante.PuedePedir(...)`).
- Las cadenas en una página Blazor solo para mostrar datos se aceptan.
- Las cadenas LINQ (`.Where(...).Select(...)`) no cuentan.
- Las navegaciones dentro de expresiones de Entity Framework (`Where`, `Include`, `ThenInclude`) se aceptan: describen los joins de la consulta, no un objeto que le pregunta a otro por sus partes. Por ejemplo, filtrar movimientos por `movimiento.Prestamo.TipoEquipamiento.Catalogo` dentro de un `Where` del repositorio.

### 6. Cohesión de la clase

- Clases con grupos de métodos que no comparten campos entre sí → **medio**: candidatas a dividirse. Principio: SRP.
- Servicios que mezclan casos de uso de conceptos distintos (por ejemplo, usuarios y préstamos) → **medio**.
- Clases de más de 300 líneas o métodos públicos de más de 20 líneas → **bajo**: señal para mirar, no un hallazgo por sí solo.
- Entidades sin comportamiento, solo con propiedades que modifican los servicios (modelo anémico) → **medio**. Principio: Experto y encapsulamiento.
- Propiedades con `set` público o colecciones expuestas como `List<T>` que otros modifican → **medio**. Principio: encapsulamiento.

### 7. Consultas a la base

En repositorios con Entity Framework:

```bash
grep -rn "\(ToList\|AsEnumerable\)()\s*\.\(Where\|Count\|Any\|First\|Single\)" src --include=*.cs
grep -rn "ObtenerTod[oa]s()\s*\.\(Where\|Count\|Any\|First\|Single\)" src/UCD.Servicios --include=*.cs
grep -rn "new ContextoUCD" src --include=*.cs
```

Los comandos son una ayuda, no una revisión completa: no encuentran las cadenas partidas en varias líneas, que es como se suelen formatear. Siempre hay que leer los métodos de consulta de cada repositorio.

- `ToList()` o `AsEnumerable()` antes de `Where`, `Any`, `Count` o `FirstOrDefault` → **alto**: trae la tabla completa a memoria. La rúbrica lo penaliza.
- Un repositorio que crea su propio `ContextoUCD` en vez de recibirlo por constructor → **alto**. Principio: DIP; además impide probarlo con la base en memoria.
- Un servicio que pide `ObtenerTodos()` para filtrar en memoria cuando el repositorio podría filtrar → **medio**. Proponer un método de consulta específico en la interfaz `IRepositorio*`.

### 8. Sustitución de Liskov (LSP)

Una subclase tiene que poder usarse en cualquier lugar donde se espera su clase base sin que el cliente note la diferencia (PPT de SOLID del curso).

```bash
grep -rn -A4 "override" src/UCD.Dominio src/UCD.Servicios --include=*.cs | grep -E "throw new|\{\s*\}"
```

- Un método sobrescrito que no hace nada o que lanza una excepción para "desactivar" lo que promete la clase base → **alto**. Es muy probable que viole LSP. Proponer que la clase base no prometa esa operación, o que la jerarquía se divida.
- Una subclase que exige más precondiciones que la base, por ejemplo validaciones más estrictas en el mismo método, → **medio**.
- Redefinir una propiedad para devolver otro valor, como `TopesConfigurables` en `Docente`, no viola LSP: es polimorfismo y el contrato se mantiene.

### 9. Segregación de interfaces (ISP)

Los clientes solo deben depender de los métodos que invocan (PPT de SOLID del curso). Una interfaz "para todo" acopla a cada cliente con métodos que no usa y obliga a cada fake a implementarla entera.

```bash
grep -rn "NotImplementedException\|throw new .*Excepcion(\"No se usa" tests/UCD.Servicios.Tests/Fakes --include=*.cs
grep -c "^\s*[A-Za-z<>?\[\], ]\+ [A-Za-z]\+(.*);" src/UCD.Dominio/*/IRepositorio*.cs src/UCD.Servicios/*/IServicio*.cs
```

- Un fake con métodos vacíos o que lanzan `NotImplementedException` porque ningún test los necesita → **medio**: la interfaz es más grande de lo que necesitan sus clientes.
- Una interfaz `IServicio*` o `IRepositorio*` cuyos clientes usan cada uno una parte distinta de los métodos → **medio**. Proponer dividirla por cliente (por ejemplo, consultas por un lado y modificaciones por otro).
- Para decidirlo, buscar quién usa cada método de la interfaz con el comando de "Dependencias entrantes" de la sección de métricas.

## Métricas por clase

Para cada clase analizada, informar:

- **Dependencias salientes:** cuántos tipos de la solución usa (parámetros del constructor, campos y tipos que crea).
- **Dependencias entrantes:** cuántas clases de `src/` la usan.

```bash
grep -rln "\bNombreDeLaClase\b" src --include=*.cs --include=*.razor | grep -v "NombreDeLaClase.cs"
```

No hay umbrales fijos. Las métricas sirven para comparar las clases entre sí y justificar los hallazgos: una clase con muchas dependencias salientes y pocos métodos cohesionados es la primera candidata a dividirse.

## Formato del reporte

```
## Cohesión y acoplamiento — <alcance>

| Clase | Dep. salientes | Dep. entrantes |
|---|---|---|
| ServicioPrestamos | 4 | 3 |

### Alto
1. `src/UCD.Servicios/Prestamos/ServicioPrestamos.cs:42` — valida el largo del motivo con un `if`; esa regla es del `Prestamo`. Principio: Experto (§3).
   Propuesta: mover la validación al constructor de `Prestamo`. Necesita un test en Dominio, así que es un ciclo RED → GREEN, no un refactor.

### Medio
...

### Bajo
...

### Resumen
<n> altos, <n> medios, <n> bajos. Refactors que se pueden aplicar sin tests nuevos: 1, 4.
```

Reglas del reporte:

- Cada hallazgo lleva `archivo:línea`, el principio y la sección de esta skill.
- La propuesta dice si es un refactor puro (se puede aplicar con los tests actuales) o si necesita un ciclo TDD nuevo.
- Agrupar repeticiones del mismo problema en un solo hallazgo.
- Si un hallazgo está en código manual, decirlo y no proponer aplicarlo.
- Si no hay hallazgos, decirlo. No inventar problemas para llenar el reporte.
- Cerrar ofreciendo aplicar los refactors puros, sin aplicarlos.

## Evidencia de uso en cada pull request

La letra pide usar la skill *"sistemáticamente"*. Para que quede evidencia, cada PR que toque `src/UCD.Dominio`, `src/UCD.Servicios` o `src/UCD.Persistencia` lleva en su descripción el resumen del reporte de la rama:

```
### Cohesión y acoplamiento
Skill cohesion-acoplamiento sobre la rama: <n> altos, <n> medios, <n> bajos.
- <hallazgo resuelto en el commit REFACTOR <sha>, o "pendiente: <motivo>">
```

Si no hubo hallazgos, se escribe igual: "sin hallazgos". Estos resúmenes se usan como evidencia en la sección de IA del documento.
