# UCD — Centro de Equipamiento

Aplicación web para la gestión del Centro de Equipamiento de una institución
universitaria. Reemplaza el registro en planillas por un sistema que organiza el
equipamiento en varios catálogos, con sus tipos y unidades físicas, gestiona el
ciclo completo de préstamo (solicitud, aprobación y devolución) y deja todos los
movimientos registrados en un historial inmutable. Los datos se guardan en una
base de datos, y el sistema suma notificaciones, un log de auditoría y la
exportación del histórico en CSV y XLSX.

Obligatorio 2 — Diseño de Aplicaciones 1 — Universidad ORT Uruguay — 2026.

Repositorio: https://github.com/IngSoft-DA1/268658_282558_368637

---

## Contexto académico

UCD (*Úsalo, cuídalo, devuélvelo entero*) es el proyecto de los dos obligatorios
de Diseño de Aplicaciones 1. El segundo extiende al primero sobre el mismo
repositorio.

- **Obligatorio 1:** el sistema completo con los datos en memoria, desarrollado
  con TDD y Clean Code, con la arquitectura documentada en UML 2.0. Cada
  integrante implementó a mano un requerimiento funcional completo.
- **Obligatorio 2:** persistencia con Entity Framework Core (Code First), varios
  catálogos y nuevas funcionalidades, evaluación del diseño con GRASP, SOLID,
  cohesión y acoplamiento, y un uso más amplio de agentes de IA configurados con
  skills y archivos `AGENTS.md`. Cada integrante implementó con TDD un
  repositorio de datos.

---

## Stack

| | |
|---|---|
| Lenguaje y plataforma | C# sobre .NET 8 |
| Interfaz de usuario | Blazor Server |
| Pruebas | MSTest 4.0.2, con TDD (RED / GREEN / REFACTOR) |
| Cobertura | JetBrains dotCover |
| Persistencia | SQL Server (Azure SQL Edge en Docker) con Entity Framework Core 8 |
| Diagramas UML | Astah |
| IDE | JetBrains Rider |

Dependencias externas:

| Paquete | Versión | Uso |
|---|---|---|
| Microsoft.EntityFrameworkCore.SqlServer | 8.0.33 | Acceso a la base |
| Microsoft.EntityFrameworkCore.Design | 8.0.33 | Migraciones |
| Microsoft.EntityFrameworkCore.InMemory | 8.0.33 | Pruebas de los repositorios |
| ClosedXML | 0.105.1 | Exportación a XLSX |
| MSTest | 4.0.2 | Pruebas unitarias |

---

## Estructura de la solución

```
UCD.sln
├── src/
│   ├── UCD.Dominio        Entidades, reglas de negocio, interfaces de repositorio
│   ├── UCD.Servicios      Casos de uso y autorización por permisos
│   ├── UCD.Persistencia   Contexto y repositorios de Entity Framework
│   └── UCD.Web            Interfaz Blazor Server y composición de dependencias
├── tests/
│   ├── UCD.Dominio.Tests
│   ├── UCD.Servicios.Tests
│   └── UCD.Persistencia.Tests
└── .claude/skills/        Skills de IA generativa propias del equipo
```

Dentro de cada proyecto los subpaquetes se agrupan por concepto del negocio
(`Usuarios`, `Equipamiento`, `Prestamos`, `Devoluciones`, `Historial`,
`Notificaciones`, `Auditoria`, `Exportacion`), de modo que el mismo concepto
aparece en cada capa que participa de él.

Las dependencias apuntan siempre hacia el dominio:

```
UCD.Web ──→ UCD.Servicios ──→ UCD.Dominio ←── UCD.Persistencia
```

`UCD.Dominio` no depende de ningún otro proyecto. Las interfaces de repositorio
(`IRepositorioUsuarios`, `IRepositorioTiposUsuario`, `IRepositorioCatalogo`,
`IRepositorioPrestamos`, `IRepositorioDevoluciones`, `IRepositorioMovimientos`,
`IRepositorioNotificaciones`, `IRepositorioAuditoria`) están declaradas en el
dominio y se implementan en `UCD.Persistencia`, por lo que `UCD.Servicios` no
conoce la persistencia. `UCD.Web` referencia `UCD.Persistencia` únicamente en
`Program.cs`, donde se registran las implementaciones en el contenedor de
dependencias.

El diseño se evaluó con los principios GRASP y SOLID, con foco en la cohesión y
el acoplamiento de cada clase y de cada servicio.

---

## Compilar y ejecutar

Requisitos: [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) y la
base de datos levantada (ver la sección siguiente).

```bash
git clone https://github.com/IngSoft-DA1/268658_282558_368637.git
cd 268658_282558_368637
dotnet restore
dotnet build
dotnet run --project src/UCD.Web
```

La aplicación queda disponible en:

- http://localhost:5200
- https://localhost:7041

Desde Rider o Visual Studio, el proyecto de arranque es **UCD.Web**.

Los datos se guardan en la base a medida que se opera y sobreviven a reiniciar la
aplicación. Al arrancar se aplican las migraciones pendientes y se crea el usuario
root si no existe.

---

## Base de datos local

Requisitos: Docker Desktop.

1. Levantar la base desde la raíz del repositorio: `docker compose up -d`
2. Instalar las herramientas del proyecto (`dotnet-ef`): `dotnet tool restore`
3. (Opcional, la aplicación también lo hace al arrancar) Crear o actualizar las tablas:
   `dotnet ef database update --project src/UCD.Persistencia --startup-project src/UCD.Web`
4. Conectarse con DBeaver u otro cliente: servidor `localhost,1433`, usuario `sa`,
   contraseña `Ucd2026!Pass`, con *Trust Server Certificate* activado.

Para apagarla: `docker compose stop`. Para borrarla junto con sus datos: `docker compose down -v`.

Si la base corre en otro servidor, en otro puerto o con otra contraseña, hay que
actualizar la cadena de conexión en `ConnectionStrings` de
`src/UCD.Web/appsettings.json`.

---

## Pruebas

```bash
dotnet test
```

El repositorio tiene más de 800 métodos de prueba repartidos en los tres
proyectos de test. Los repositorios se prueban con el proveedor en memoria de
Entity Framework Core. Para correr un proyecto en particular:

```bash
dotnet test tests/UCD.Dominio.Tests
dotnet test tests/UCD.Servicios.Tests
dotnet test tests/UCD.Persistencia.Tests
```

Las pruebas siguen la estructura AAA (Arrange, Act, Assert) y los principios
FIRST. Por eso los repositorios se prueban contra el proveedor en memoria y no
contra la base en Docker, que es la que usa la aplicación en ejecución.

La cobertura se mide con dotCover desde Rider, sobre `UCD.Dominio`, `UCD.Servicios` y `UCD.Persistencia`.
La meta es al menos un 90 % de cobertura de líneas por funcionalidad.

---

## Acceso a la aplicación

| Rol | Correo | Contraseña |
|---|---|---|
| Administrador (root) | `root@ucd.edu.uy` | `Root1234` |

El usuario root se crea al arrancar la aplicación si no existe, junto con el tipo
de usuario Administrador. Los otros cinco tipos de usuario, los demás usuarios,
los catálogos y los préstamos de prueba vienen en el respaldo con datos; sin
cargarlo no se pueden registrar usuarios. Los usuarios que se autorregistran
eligen su contraseña y quedan con tipo `SinPermisos` hasta que un administrador
les asigne uno.

---

## Datos de prueba

Los datos de prueba no están embebidos en el código: salvo el usuario root y el
tipo Administrador, todo se carga desde un respaldo de la base. Hay dos
respaldos, uno vacío y otro con datos. El respaldo con datos incluye como mínimo:

- root y un segundo administrador
- un supervisor y un funcionario del centro de equipamiento
- dos docentes y dos estudiantes
- dos catálogos, cada uno con al menos cuatro tipos de equipamiento y seis
  unidades físicas por tipo
- un estudiante con un préstamo en cada estado y sus movimientos en el historial
- los registros del log de auditoría de esas operaciones

---

## Funcionalidades

| RF | Funcionalidad |
|---|---|
| RF1 | Gestión de usuarios, tipos y permisos |
| RF2 | Registro en el sistema |
| RF3 | Ingreso y cambio de contraseña |
| RF4 | Catálogo, tipos de equipamiento y unidades físicas |
| RF5 | Consultas al catálogo |
| RF6 | Préstamos |
| RF7 | Mis solicitudes y retiros |
| RF8 | Devoluciones |
| RF9 | Consulta de inventario |
| RF10 | Registro histórico |

En el Obligatorio 2 se agregan:

| Requerimiento | Funcionalidad |
|---|---|
| 1.1 | Persistencia en Azure SQL Edge con Entity Framework Core (Code First) |
| 2.1 | Tipos de usuario modificables: descripción, imagen y topes |
| 2.2 | Gestión de varios catálogos: crear, modificar y eliminar |
| 2.3 | Consultas de catálogo, inventario e historial por catálogo |
| 2.4 | Préstamos por catálogo, con control de topes |
| 2.5 | Notificaciones al ingresar |
| 2.6 | Log de auditoría con filtros por fechas y por usuario |
| 2.7 | Exportación del histórico en CSV y XLSX |

Desarrollo manual, sin agentes de IA y con TDD:

- Obligatorio 1: **RF2** (Federica), **RF5** (Matías) y **RF6** (Franco).
- Obligatorio 2: los repositorios con Entity Framework de **Usuario** (Federica),
  **Catálogo** (Matías) y **Préstamo** (Franco).

---

## Tipos de usuario y permisos

| Tipo | Operaciones |
|---|---|
| Administrador | Todas. Es el único que cambia el tipo de otros usuarios, los desactiva, modifica los tipos de usuario y consulta el log de auditoría. |
| Supervisor | Gestiona catálogos, tipos de equipamiento y unidades físicas; aprueba o rechaza solicitudes; registra devoluciones; consulta préstamos e historial; exporta el histórico. |
| Funcionario del centro de equipamiento | Consulta el catálogo, gestiona las unidades físicas y su estado, realiza préstamos y recibe devoluciones. |
| Docente | Consulta el catálogo y la disponibilidad, solicita préstamos, sigue sus solicitudes y retiros y consulta el historial. |
| Estudiante | Consulta el catálogo y la disponibilidad, solicita préstamos y sigue sus solicitudes y retiros. |
| SinPermisos | Ninguna, hasta que un administrador le asigne otro tipo. |

Cada tipo tiene una descripción de hasta 100 caracteres, una imagen que lo
identifica y dos topes configurables: unidades físicas por catálogo y préstamos
concurrentes. La imagen se guarda en la base en base64 y se ve durante todo el
uso de la aplicación. El tope de préstamos suma los de todos los catálogos que
estén solicitados, aprobados, activos o en espera de aprobación.

---

## Reglas de negocio

Resumen de las principales reglas que valida el sistema.

**Usuarios**

- El DNI es una cédula uruguaya válida según su dígito verificador. Nombre y
  apellido tienen entre 2 y 50 caracteres y el correo debe tener un formato
  válido. No puede haber dos usuarios con el mismo DNI ni con el mismo correo.
- Un usuario desactivado no puede ingresar ni operar.
- El sistema nunca queda sin un administrador activo: root no puede
  desactivarse mientras no exista otro administrador activo.
- Los usuarios con credenciales iniciales deben cambiar la contraseña en el
  primer ingreso. Para cambiarla hay que ingresar la contraseña actual.

**Catálogos y tipos de equipamiento**

- Puede haber varios catálogos, cada uno con un nombre único de entre 3 y 80
  caracteres. La eliminación es lógica y solo se permite si el catálogo no
  tiene préstamos activos ni en espera de aprobación.
- Cada tipo de equipamiento pertenece a un único catálogo y a una única
  categoría: Computación, Audiovisual, Laboratorio, Electrónica o Accesorios.
  Un tipo con el mismo nombre en otro catálogo es un tipo distinto.
- De cada tipo se registra el nombre (3 a 80 caracteres), la descripción (hasta
  300), la duración máxima de préstamo (mayor que cero), si requiere aprobación
  previa y su estado (activo o discontinuado). Un tipo discontinuado no admite
  nuevas unidades ni préstamos.

**Unidades físicas**

- La identificación institucional tiene el formato `AAA-0000` (tres letras
  mayúsculas, un guion y cuatro dígitos) y es única. El número de serie es
  opcional y, cuando existe, también es único. La ubicación tiene entre 3 y 80
  caracteres.
- Estados: disponible, prestada, en mantenimiento o dada de baja. Una unidad en
  mantenimiento o dada de baja no se presta, una prestada no puede darse de
  baja directamente y una dada de baja no vuelve a estar disponible.
- Las cantidades del inventario se calculan a partir del estado de cada unidad.

**Préstamos**

- Cada préstamo corresponde a un único usuario y a un único tipo de
  equipamiento, y todas sus unidades pertenecen al mismo catálogo. Un usuario
  puede tener solicitudes en distintos catálogos.
- Al solicitar se valida que el usuario esté activo y habilitado, que el tipo
  esté activo y que no se superen los topes de su tipo de usuario. El sistema
  calcula la fecha esperada de devolución a partir de la duración máxima del tipo.
- Si el tipo requiere aprobación, la solicitud queda pendiente hasta que un
  usuario habilitado la apruebe o la rechace, registrando el motivo del rechazo.
  Al aprobar se vuelven a validar el usuario y la disponibilidad. Si no requiere
  aprobación, el sistema asigna las unidades y el préstamo queda activo. Si no
  hay unidades disponibles, la solicitud se rechaza.
- Estados: solicitado, aprobado, rechazado, activo y devuelto.

**Devoluciones**

- Las registra un funcionario o un supervisor sobre un préstamo activo, con la
  fecha y hora (no anterior al inicio del préstamo), la condición de la unidad y
  observaciones opcionales.
- Una unidad que vuelve sin observaciones queda disponible. Si vuelve con fallas
  o dañada, pasa a mantenimiento.

**Historial, notificaciones, auditoría y exportación**

- Cada movimiento guarda la fecha y hora, el tipo, el usuario solicitante, el
  usuario que aprobó o rechazó y la unidad involucrada. Los movimientos no se
  modifican ni se eliminan.
- Al ingresar, cada usuario ve las notificaciones de sus solicitudes aprobadas o
  rechazadas y de sus préstamos vencidos sin devolver. Puede marcarlas como
  leídas para que dejen de aparecer.
- El log de auditoría registra los registros de usuarios, los préstamos en todos
  sus estados y las devoluciones, con timestamp ISO-8601, usuario y acción.
- Administradores y supervisores pueden exportar los préstamos y devoluciones de
  un rango de fechas a CSV o XLSX.

---

## Errores conocidos

- El filtro por estado del catálogo no ofrece la opción "todos". `FiltroCatalogo`
  compara siempre contra un único estado, así que se puede filtrar por activos o
  por discontinuados, pero no ver ambos a la vez.
- La sesión se guarda en memoria por conexión. Recargar la página (F5) o escribir
  una dirección a mano cierra la sesión y vuelve al ingreso.

---

## Convenciones de trabajo

**GitFlow.** `main` y `develop` son ramas permanentes. El trabajo se hace en
ramas `feature/rfNN-descripcion`, `fix/descripcion`, `refactor/descripcion` o
`chore/descripcion`, que se integran a `develop` por pull request. Cada pull
request lo revisa otro integrante del equipo antes del merge. Cada entrega se
integra de `develop` a `main` y se publica con un release y su tag.

**Commits.** El código desarrollado con TDD usa los prefijos `RED:`, `GREEN:` y
`REFACTOR:` en mayúsculas, uno por paso del ciclo. La interfaz usa `feat:`, la
configuración y las migraciones usan `chore:`, y los tests que cubren
comportamiento ya existente usan `test:`.

**Código.** Identificadores en ASCII. Lenguaje del dominio en español.
Campos privados en camelCase sin prefijo. Validaciones como métodos de
instancia. Se siguen los lineamientos de Clean Code y las convenciones de
codificación de C#.

**Usabilidad.** La interfaz se diseñó aplicando las heurísticas de usabilidad de
Nielsen.

---

## Uso de IA generativa

El equipo usó Claude (Anthropic) como apoyo, dentro de los límites que fija la
letra. Los requerimientos de desarrollo manual de las dos entregas se
desarrollaron sin generación de código por IA.

Las instrucciones para los agentes están en `AGENTS.md`, en la raíz y en cada
proyecto, siguiendo las recomendaciones de [agents.md](https://agents.md/). Las
skills propias del equipo están versionadas en `.claude/skills/`:

- **`cohesion-acoplamiento`** — analiza la cohesión y el acoplamiento de una
  clase, una carpeta o una rama y reporta los hallazgos con su principio. Su
  resumen va en la descripción de cada pull request que toca dominio, servicios o
  persistencia.
- **`convenciones-csharp-ucd`** — revisa naming, identificadores ASCII, idioma,
  uso de `var` y `readonly`, orden de miembros y correspondencia entre carpeta y
  namespace. Clasifica los hallazgos en bloqueantes, importantes o menores.
- **`revision-pre-pr`** — checklist previo a cada pull request: nombre de rama
  según GitFlow, secuencia RED/GREEN/REFACTOR, build, tests, archivos que no
  deben versionarse y calidad de los tests (AAA y FIRST).
- **`respuestas-foro`** — respuestas del docente en el foro por requerimiento,
  para verificar que el código las respete y distinguirlas de las decisiones del
  equipo.

El detalle completo del uso de IA generativa está en la documentación de la
entrega.

---

## Equipo

| Integrante | Número de estudiante |
|---|---|
| Federica Aguilera | 268658 |
| Matías Martínez | 282558 |
| Franco Trenche | 368637 |

Docentes: Guillermo Areosa, Sebastián Benitez.
