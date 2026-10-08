---
name: convenciones-csharp-ucd
description: Convenciones de estilo C# del proyecto UCD (Obligatorio DA1, .NET 8) — naming por tipo de elemento (clases, métodos, excepciones *Excepcion, interfaces IRepositorio*/IServicio*, tests Metodo_Escenario_Resultado, fakes *Fake), identificadores ASCII sin ñ ni tildes, español del dominio, var, readonly/const, auto-properties, orden de miembros y carpeta/namespace por capa (UCD.Dominio, UCD.Servicios, UCD.Persistencia, UCD.Web, tests). Usar SIEMPRE que se escriba o modifique un archivo .cs en src/ o tests/ de este repo — antes de cada commit RED, GREEN o REFACTOR —, al crear una clase, excepción, interfaz, servicio, repositorio, fake o test nuevo y haya que decidir su nombre o su carpeta, cuando se pregunte "¿cómo lo llamo?" o si algo está bien escrito, y cuando se pida revisar estilo, naming o convenciones de un archivo, rama o PR. No cubre diseño (SOLID, acoplamiento, responsabilidades) ni el checklist de PR (ver revision-pre-pr).
---

# Convenciones C# — UCD

Verifica que el código C# del repo siga las [convenciones de codificación de C# de Microsoft](https://learn.microsoft.com/dotnet/csharp/fundamentals/coding-style/coding-conventions) y las decisiones de estilo propias del equipo. Cuando una decisión del proyecto difiere de Microsoft, **gana la del proyecto** y se indica así en el hallazgo.

**Alcance:** solo estilo y convenciones. Problemas de diseño (responsabilidades, acoplamiento, Demeter, validaciones en la capa equivocada) quedan fuera; si aparecen, mencionarlos en una línea al final como "fuera de alcance" sin desarrollarlos.

## Qué revisar

Por defecto, los archivos `.cs` modificados en la rama actual respecto de `develop`:

```bash
git diff --name-only origin/develop...HEAD -- '*.cs'
```

Si el usuario indica archivos, carpetas o una PR, revisar eso. Leer cada archivo completo antes de opinar: la línea citada tiene que existir.

## 1. Naming por tipo de elemento

| Elemento | Convención | Ejemplo en el repo |
|---|---|---|
| Namespace, clase, record, enum, valor de enum | PascalCase | `UCD.Dominio.Prestamos`, `EstadoPrestamo.Activo` |
| Interfaz | `I` + PascalCase | `IRepositorioCatalogo` |
| Método, propiedad, evento | PascalCase | `SumarDiasHabiles`, `FechaInicio` |
| Constante (`const`) y `static readonly` | PascalCase | `LargoMinimoDni`, `PermisosSupervisor` |
| Parámetro, variable local | camelCase | `fechaInicio`, `tipoEquipamiento` |
| Campo privado de instancia | camelCase **sin** `_` (decisión del proyecto; Microsoft sugiere `_camelCase`) | `repositorio`, `unidadesAsignadas` |
| Excepción | sufijo `Excepcion` (sin tilde), hereda de `DominioExcepcion` o `ServicioExcepcion` | `CantidadInvalidaExcepcion` |
| Clase de test | `<ClaseProbada>Test` | `PrestamoTest` |
| Método de test | `Metodo_Escenario_ResultadoEsperado` | `Constructor_SolicitanteNulo_LanzaSolicitanteNuloExcepcion` |
| Fake de test | `<Interfaz sin I>Fake` en `Fakes/` | `RepositorioCatalogoFake` |

Además:
- Booleanos (propiedades y métodos) se leen como pregunta: `Es…`, `Esta…`, `Tiene…`, `Puede…` (`EstaActivo`, `TieneUnidadFisica`, `PuedeSolicitarUnidades`).
- Métodos con verbo en infinitivo (`Aprobar`, `ValidarCantidad`); propiedades con sustantivo.
- Sin abreviaturas ni nombres de una letra fuera de lambdas cortas e índices de `for`. En lambdas LINQ el proyecto usa nombres completos (`unidad => unidad.Estado`).
- Sin números como sufijo para distinguir variables (`tipoEquipamiento1`, `tipoEquipamiento2`) cuando un nombre descriptivo es posible; en tests es **menor**.
- Un tipo público por archivo; el nombre del archivo coincide con el del tipo.

## 2. Identificadores en ASCII

Nombres de tipos, miembros, parámetros, variables, namespaces y **archivos** solo con caracteres ASCII: sin `ñ`, sin tildes, sin `ü`. Los literales `string` (mensajes de excepción, datos de prueba) sí pueden y deben llevar tildes y `ñ`.

- Correcto: `Contrasena`, `ValidarDescripcion`, `"La contraseña es obligatoria"`.
- Incorrecto: `ContraseñaEsCorrecta`, `ContraseñaInvalidaExcepcion.cs`.

Búsqueda rápida de candidatos (revisar a mano, el grep también encuentra strings y comentarios):

```bash
git diff origin/develop...HEAD -- '*.cs' | grep '^+' | LC_ALL=C grep -n '[^	 -~]'
git -c core.quotepath=false ls-files '*.cs' | LC_ALL=C grep '[^ -~]'
```

Renombrar un identificador que ya existe en `develop` afecta a otros integrantes: reportarlo, pero si no lo introdujo la rama revisada, marcarlo **menor** y aclarar "preexistente".

## 3. Consistencia de idioma

El dominio, los servicios, los tests y los mensajes están en **español**. Se aceptan en inglés solo:
- Nombres impuestos por el framework o la plantilla: `Program`, `App`, `Routes`, `MainLayout`, `Main`, `ToString`, `Equals`, `GetHashCode`, `Dispose`, atributos MSTest.
- Términos técnicos sin traducción natural ya usados en el repo (`Fake`).

Hallazgos típicos: mezcla dentro de un mismo nombre (`GetNombre`, `UnidadFisicaList`, `IsActivo`), métodos en inglés junto a sus pares en español (`Add` al lado de `AgregarTipoEquipamiento`), mensajes de excepción en inglés.

## 4. Uso de `var`

Regla de Microsoft, que es la que sigue el repo:
- `var` cuando el tipo es **evidente** en el lado derecho: `new`, cast explícito, literal.
  `var prestamo = new Prestamo(...);`
- Tipo explícito cuando **no** es evidente, típicamente el retorno de un método:
  `Catalogo catalogo = repositorio.Obtener();`
- No usar `var` en lugar de `int`/`string`/`bool` cuando el valor viene de una expresión no obvia.
- En `foreach`, tipo explícito si el elemento no es obvio por el nombre de la colección.

No reportar el uso de `var` con `new` como hallazgo; reportar solo la falta de tipo explícito donde el tipo no se deduce leyendo la línea.

## 5. `readonly` y constantes

- Campo asignado solo en el constructor o en su inicializador → `readonly`.
- Colecciones internas: `private readonly List<T>` expuestas como `IReadOnlyList<T>` (patrón de `Prestamo.unidadesAsignadas` y `TipoEquipamiento.unidadesFisicas`). Exponer la `List<T>` mutable es **importante**.
- Valores fijos de compilación (largos, límites, cantidades) → `private const`. Números mágicos repetidos en el código o en varios tests → **importante**.
- Colecciones o instancias fijas compartidas → `private static readonly`.
- En tests, datos de prueba repetidos como `private const` al inicio de la clase (patrón de `ServicioConsultaCatalogoTest`).

## 6. Auto-properties

Decisión del equipo para el estado de las entidades del dominio:
- `public T Prop { get; private set; }` para estado que solo cambia la propia entidad.
- `{ get; }` solo cuando el objeto es inmutable tras el constructor. `Movimiento` y sus subclases son la excepción documentada; en el resto no mezclar `{ get; }` con `{ get; private set; }` dentro de una misma clase sin motivo.
- `{ get; set; }` público solo si la propiedad se asigna por inicializador de objeto y no requiere validación (`TipoEquipamiento.AprobacionPrevia`), o con `required` si es obligatoria.
- Si el setter valida, usar campo privado + propiedad con cuerpo (patrón de `TipoEquipamiento.Nombre`).
- Propiedad calculada → expression-bodied (`=> unidadesAsignadas`).
- Campo privado + propiedad trivial `get { return campo; } set { campo = value; }` sin lógica → **menor**: debería ser auto-property.
- Campos públicos → **importante**.

## 7. Organización de miembros dentro de la clase

Orden que sigue el repo:

1. Constantes (`const`) y `static readonly`
2. Campos privados (`readonly` primero)
3. Propiedades públicas, luego privadas
4. Constructores
5. Métodos públicos
6. Métodos privados (validaciones `Validar…` y helpers), en el orden en que se usan

En clases de test: constantes → campos → `[TestInitialize]` → helpers `Crear…` → `[TestMethod]`s agrupados por método probado.

Otras reglas de formato:
- Una clase por archivo, namespace con alcance de archivo (`namespace X;`).
- Llaves en línea propia (Allman); llaves también en `if` de una sola línea, como en el resto del repo.
- `using` sin usar → **menor**.
- Modificador de acceso siempre explícito (`private void`, no `void`).
- Validaciones de instancia, no `static`, por convención del equipo; los helpers de test `Crear…` pueden ser `static`.

## 8. Carpetas, namespaces y capas

```
src/UCD.Dominio/<Concepto>/         namespace UCD.Dominio.<Concepto>
src/UCD.Dominio/Excepciones/        namespace UCD.Dominio.Excepciones
src/UCD.Servicios/<Concepto>/       namespace UCD.Servicios.<Concepto>
src/UCD.Servicios/Excepciones/      namespace UCD.Servicios.Excepciones
src/UCD.Persistencia/<Concepto>/    namespace UCD.Persistencia.<Concepto>
src/UCD.Web/                        Blazor (UI)
tests/UCD.<Capa>.Tests/<Concepto>/  namespace UCD.<Capa>.Tests.<Concepto>
```

Conceptos existentes: `Usuarios` (con `Tipos`), `Equipamiento`, `Prestamos`, `Historial`.

Verificar:
- El namespace coincide con la ruta de la carpeta → si no, **importante**.
- Las interfaces de repositorio (`IRepositorio…`) van en `UCD.Dominio/<Concepto>/`; sus implementaciones en `UCD.Persistencia/<Concepto>/`.
- Las interfaces e implementaciones de servicio (`IServicio…`, `Servicio…`) van en `UCD.Servicios/<Concepto>/`.
- Excepciones de dominio en `UCD.Dominio/Excepciones/`; de servicio en `UCD.Servicios/Excepciones/`. Una excepción con el mismo nombre en ambas capas → **importante** (ambigüedad en `using`).
- El test de una clase está en el proyecto de test de su capa, en la carpeta espejo.
- Archivos sueltos de plantilla (`Counter.razor`, `Weather.razor`) no se reportan salvo que la rama los modifique.

## Prioridad de los hallazgos

- **Bloqueante:** rompe la compilación o la correspondencia namespace/carpeta de forma que otro código no encuentra el tipo; identificador o archivo nuevo con caracteres no ASCII; nombre que contradice lo que hace (un `EstaActivo` que activa).
- **Importante:** naming fuera de la tabla, mezcla de idiomas, colección mutable expuesta, campo público, `readonly` faltante en campo de dependencia, número mágico repetido, excepción duplicada entre capas.
- **Menor:** orden de miembros, `using` sin usar, `var` donde el tipo no es evidente, propiedad trivial con campo, problemas preexistentes que la rama no introdujo.

## Formato de salida

```
## Convenciones C# — <rama o archivos revisados>

### Bloqueante
- `<archivo>:<línea>` — `ValidarContraseña`: identificador nuevo con `ñ`. Convención: identificadores ASCII (§2).
  Corrección: renombrar a `ValidarContrasena`.

### Importante
- ...

### Menor
- ...

Fuera de alcance (diseño): <una línea por tema, o se omite la sección>
```

Reglas del reporte:
- Cada hallazgo con `archivo:línea` real, el elemento concreto y la convención incumplida con su sección.
- Agrupar repeticiones del mismo problema en un solo hallazgo con todas las líneas (`Prestamo.cs:12, 18, 25`).
- Omitir las secciones vacías. Si no hay ningún hallazgo: `Sin hallazgos de convenciones en <alcance>.` No inventar observaciones para llenar el reporte.
- No modificar archivos salvo que el usuario lo pida después del reporte.
