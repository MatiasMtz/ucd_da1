# UCD — Centro de Equipamiento

Aplicación web para la gestión del Centro de Equipamiento de una institución
universitaria. Reemplaza el registro en planillas por un sistema que mantiene un
catálogo único de tipos de equipamiento con sus unidades físicas, gestiona el
ciclo completo de préstamo (solicitud, aprobación, entrega y devolución) y deja
todos los movimientos registrados en un historial inmutable.

Obligatorio 1 — Diseño de Aplicaciones 1 — Universidad ORT Uruguay — 2026.

Repositorio: https://github.com/IngSoft-DA1/268658_282558_368637

---

## Stack

| | |
|---|---|
| Lenguaje y plataforma | C# sobre .NET 8 |
| Interfaz de usuario | Blazor Server |
| Pruebas | MSTest 4.0.2, con TDD (RED / GREEN / REFACTOR) |
| Cobertura | JetBrains dotCover |
| Persistencia | En memoria, detrás de interfaces de repositorio |
| Diagramas UML | Astah |
| IDE | JetBrains Rider |

No hay dependencias externas en el código de la aplicación: solo .NET 8 y Blazor
Server, incluidos en el SDK. Los proyectos de prueba usan únicamente MSTest.

---

## Estructura de la solución

```
UCD.sln
├── src/
│   ├── UCD.Dominio        Entidades, reglas de negocio, interfaces de repositorio
│   ├── UCD.Servicios      Casos de uso y autorización por permisos
│   ├── UCD.Persistencia   Repositorios en memoria
│   └── UCD.Web            Interfaz Blazor Server y composición de dependencias
├── tests/
│   ├── UCD.Dominio.Tests
│   ├── UCD.Servicios.Tests
│   └── UCD.Persistencia.Tests
└── .claude/skills/        Skills de IA generativa propias del equipo
```

Dentro de cada proyecto los subpaquetes se agrupan por concepto del negocio
(`Usuarios`, `Equipamiento`, `Prestamos`, `Devoluciones`, `Historial`), de modo
que el mismo concepto aparece en cada capa que participa de él.

Las dependencias apuntan siempre hacia el dominio:

```
UCD.Web ──→ UCD.Servicios ──→ UCD.Dominio ←── UCD.Persistencia
```

`UCD.Dominio` no depende de ningún otro proyecto. Las interfaces de repositorio
(`IRepositorioUsuarios`, `IRepositorioCatalogo`, `IRepositorioPrestamos`,
`IRepositorioDevoluciones`, `IRepositorioMovimientos`) están declaradas en el
dominio y se implementan en `UCD.Persistencia`, por lo que `UCD.Servicios` no
conoce la persistencia. `UCD.Web` referencia `UCD.Persistencia` únicamente en
`Program.cs`, donde se registran las implementaciones en el contenedor de
dependencias, y en `Datos`, que carga los datos iniciales.

---

## Compilar y ejecutar

Requisitos: [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).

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

Todos los datos se guardan en memoria, de esta forma, al detener la aplicación se pierden los
cambios y al volver a iniciarla se recargan los datos iniciales.

---

## Base de datos local

Requisitos: Docker Desktop con WSL 2.

1. Levantar la base desde la raíz del repositorio: `docker compose up -d`
2. Instalar las herramientas del proyecto (`dotnet-ef`): `dotnet tool restore`
3. Crear o actualizar las tablas:
   `dotnet ef database update --project src/UCD.Persistencia --startup-project src/UCD.Web`
4. Conectarse con DBeaver u otro cliente: servidor `localhost,1433`, usuario `sa`,
   contraseña `Ucd2026!Pass`, con *Trust Server Certificate* activado.

Cada vez que se baja de `develop` una migración nueva, hay que repetir el paso 3.

Para apagarla: `docker compose stop`. Para borrarla junto con sus datos: `docker compose down -v`.

---

## Pruebas

```bash
dotnet test
```

El repositorio tiene 479 métodos de prueba repartidos en 39 archivos de los tres
proyectos de test. Para correr un proyecto en particular:

```bash
dotnet test tests/UCD.Dominio.Tests
dotnet test tests/UCD.Servicios.Tests
dotnet test tests/UCD.Persistencia.Tests
```

La cobertura se mide con dotCover desde Rider, sobre `UCD.Dominio`, `UCD.Servicios` y `UCD.Persistencia`.

---

## Acceso a la aplicación

| Rol | Correo | Contraseña |
|---|---|---|
| Administrador | `root@ucd.edu.uy` | `Root1234` |
| Estudiante | `estudiante@ucd.edu.uy` | `Inicial1234` |
| Docente | `docente@ucd.edu.uy` | `Inicial1234` |
| Funcionario del Centro | `funcionario@ucd.edu.uy` | `Inicial1234` |
| Supervisor | `supervisor@ucd.edu.uy` | `Inicial1234` |

Los cinco usuarios vienen precargados. Los cuatro de demostración deben cambiar
la contraseña en el primer ingreso. Los usuarios que se autorregistran eligen 
su contraseña y quedan con tipo `SinPermisos` hasta que un administrador les 
asigne uno.

El catálogo también viene precargado con tipos de equipamiento de varias
categorías y sus unidades físicas, incluido un tipo discontinuado para poder
probar el filtro por estado.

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

Los requerimientos de desarrollo manual son **RF2** (Federica), **RF5** (Matías)
y **RF6** (Franco).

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
request lo revisa otro integrante del equipo antes del merge.

**Commits.** El código desarrollado con TDD usa los prefijos `RED:`, `GREEN:` y
`REFACTOR:` en mayúsculas, uno por paso del ciclo. El código sin test asociado
—principalmente la interfaz— usa `feat:`.

**Código.** Identificadores en ASCII. Lenguaje del dominio en español. 
Campos privados en camelCase sin prefijo. Validaciones como métodos de
instancia. Se siguen los lineamientos de Clean Code y las convenciones de
codificación de C#.

---

## Uso de IA generativa

El equipo usó Claude (Anthropic) como apoyo, dentro de los límites que fija la
letra. Los requerimientos de desarrollo manual (RF2, RF5 y RF6) se desarrollaron
sin generación de código por IA.

Las skills propias del equipo están versionadas en `.claude/skills/`:

- **`convenciones-csharp-ucd`** — revisa naming, identificadores ASCII, idioma,
  uso de `var` y `readonly`, orden de miembros y correspondencia entre carpeta y
  namespace. Clasifica los hallazgos en bloqueantes, importantes o menores.
- **`revision-pre-pr`** — checklist previo a cada pull request: nombre de rama
  según GitFlow, secuencia RED/GREEN/REFACTOR, build, tests, archivos que no
  deben versionarse y calidad de los tests (AAA y FIRST).
- **`respuestas-foro`** — respuestas del docente en el foro por requerimiento,
  para verificar que el código las respete y distinguirlas de las decisiones del
  equipo.

El detalle completo del uso de IA generativa está en la sección 8 de la
documentación.

---

## Equipo

| Integrante | Número de estudiante |
|---|---|
| Federica Aguilera | 268658 |
| Matías Martínez | 282558 |
| Franco Trenche | 368637 |

Docentes: Guillermo Areosa, Sebastián Benitez.
