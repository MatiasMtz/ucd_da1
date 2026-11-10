# Flujo de trabajo del equipo — Obligatorio 2

Plan de tareas, dueños, dependencias y decisiones. Sirve para saber de quién es cada parte, qué falta antes de empezar una tarea y qué hay que documentar. Antes de tocar código de otra tarea, verificá quién es el dueño y si tiene una PR abierta (`gh pr list --base develop`).

## Federica

| ID | Tarea | Depende de |
|---|---|---|
| FE1 | Subir las preguntas al foro | — |
| FE2 | Agregar las aclaraciones del foro 2 a `respuestas-foro` | — |
| FE3 | Crear y probar la skill de cohesión y acoplamiento | — |
| FE4 | Crear `AGENTS.md` | — |
| FE5 | Pasar los datos del tipo de usuario a valores modificables | — |
| FE6 | **Repositorio de Usuario con EF (manual)** | MA2, FE7 |
| FE7 | Repositorio de tipos de usuario con su mapeo | MA2, FE5 |
| FE8 | Modificar tipos de usuario: servicio y pantalla | FE5, FE7 |
| FE9 | Alta de usuarios por el Administrador | FE5 |
| FE10 | Adaptar registro, ingreso y gestión de usuarios a la base | FE6, FE9 |
| FE11 | Log de auditoría: modelo y repositorio | MA2 |
| FE12 | Registrar en el log las acciones de usuarios | FE10, FE11 |
| FE13 | Registrar en el log préstamos y devoluciones | FE11, FR3, FR5, FR7 |
| FE14 | Pantalla del log de auditoría | FE11 |
| FE15 | Carátula y descripción general | TO4 |
| FE16 | Diagrama de clases del dominio | TO4 |
| FE17 | Decisiones y supuestos | TO4 |
| FE18 | Diagramas de RF2: clases y secuencia | FE10 |
| FE19 | Descripción del repositorio de Usuario y anexo TDD | FE6 |
| FE20 | Mecanismo: diseño de servicios y acoplamiento | TO4 |
| FE21 | Sección de IA y dependencias externas | FE3, FE4, TO7, MA11 |
| FE22 | Armar el documento final | Todas las secciones del documento |
| FE23 | Entregar en Gestión | FE22 |

## Matías

| ID | Tarea | Depende de |
|---|---|---|
| MA1 | Docker con Azure SQL Edge y paquetes de EF | — |
| MA2 | Contexto de EF y primera migración | MA1 |
| MA3 | Varios catálogos en el dominio y vínculo con los tipos | — |
| MA4 | Ajustar reglas de tipos y unidades | MA3 |
| MA5 | **Repositorio de Catálogo con EF (manual)** | MA2, MA3 |
| MA6 | Gestión de catálogos: crear y modificar | MA5 |
| MA7 | Eliminar catálogos | MA6, FR4 |
| MA8 | Consultas de catálogo e inventario por catálogo | MA6 |
| MA9 | Pantallas de tipos y unidades dentro de un catálogo | MA4, MA6 |
| MA10 | Repositorio de movimientos y datos que faltan | MA2, MA3, FE6 |
| MA11 | Exportación: servicio CSV y XLSX | MA10, FR2 |
| MA12 | Exportación: pantalla | MA11 |
| MA13 | Conectar la app a la base | FE6, FE7, FE10, FE11, MA5, MA10, FR4, FR7, FR8 |
| MA14 | Diagramas de paquetes y análisis de modificabilidad | MA13 |
| MA15 | Diagramas de RF5: clases y secuencia | MA8 |
| MA16 | Descripción del repositorio de Catálogo y anexo TDD | MA5 |
| MA17 | Mecanismos: eliminación de catálogos y exportación | MA7, MA11 |
| MA18 | Reporte de cobertura con dotCover | TO1, TO4 |
| MA19 | Instalación y prueba desde cero | FR11, TO4 |
| MA20 | Merge a main, carpeta compilada, Release y Tag | TO4, TO5, MA19 |

## Franco

| ID | Tarea | Depende de |
|---|---|---|
| FR1 | Quitar el estado Aprobado | — |
| FR2 | Quitar la entrega del Funcionario | FR1 |
| FR3 | Flujo de solicitud y aprobación según el foro | FR2 |
| FR4 | **Repositorio de Préstamo con EF (manual)** | MA2, FR1, FE6, MA5 |
| FR5 | Topes de unidades y préstamos concurrentes | FE5, MA3, FR3 |
| FR6 | Solicitud por catálogo | FR5, MA8 |
| FR7 | Repositorio de devoluciones y adaptación de RF8 | FR4 |
| FR8 | Notificaciones: modelo y repositorio | MA2, FR4 |
| FR9 | Notificaciones: generación y pantalla | FR3, FR8 |
| FR10 | Adaptar consultas y pantallas de préstamos a la base | FR4, FR7 |
| FR11 | Scripts SQL: base vacía y con datos | MA13, FE12, FE13, FR9 |
| FR12 | Sacar los datos embebidos del código | FR11 |
| FR13 | Cuentas y datos para el video | FR11 |
| FR14 | Revisión de usabilidad | FE8, FE14, MA9, MA12, FR6, FR9 |
| FR15 | Diagramas de RF6: clases y secuencia | FR10 |
| FR16 | Descripción del repositorio de Préstamo y anexo TDD | FR4 |
| FR17 | Mecanismo: control de cantidades según el tipo de usuario | FR5 |
| FR18 | Video narrado | FR13, FR14, MA20 |
| FR19 | Subir el link del video a Aulas | FR18 |

## Los tres

| ID | Tarea | Depende de |
|---|---|---|
| TO1 | Reescribir los tests de la entrega 1 que se rompan | MA13 |
| TO2 | Usar la skill de cohesión en cada PR | FE3 |
| TO3 | GitFlow, PR cruzados y control de commits | — |
| TO4 | Prueba completa de la app | FR11, FR12, FR14, TO1 |
| TO5 | Revisión final contra la rúbrica | TO4, FE22 |
| TO6 | Preparar la defensa | TO4 |
| TO7 | Pasar a Federica el uso de IA de cada uno | TO4 |

TO2 y TO3 siguen durante toda la entrega.

## Orden de trabajo

| Fecha | Tareas |
|---|---|
| Mié 4/11 | FE1, FE2, FE3, FE4, FE5, MA1, MA2, MA3, FR1, FR2 |
| Jue 5/11 | FE7, MA4, primer control de commits, revisar el foro (cerró a las 21:00) |
| Vie 6/11 | FE6, MA5, MA10, FE11 |
| Sáb 7/11 | FR3, FR4, FR5, FE8, FE9, MA6, segundo control de commits |
| Dom 8/11 | FE10, FE12, FE14, FR7, FR8, FR10, MA7, MA8, MA9 |
| Lun 9/11 | FR6, FR9, MA11, MA12, FE13, tercer control de commits |
| Mar 10/11 | MA13, TO1, FR11, FR12, FR13, FR14, TO4 |
| Mié 11/11 | FE15 a FE22, MA14 a MA19, FR15 a FR17, TO5, TO7 |
| Jue 12/11, antes de las 21:00 | MA20, FE23 |
| Hasta el jue 19/11 | FR18, FR19 |
| Hasta la defensa | TO6 |

**Camino crítico:** `MA1 → MA2 → FE7 → FE6 → FR4 → FR7 / FR8 → MA13 → FR11 → TO4 → MA20 → FR18`

## Decisiones del equipo a documentar

| Decisión | Propuesta | Quién |
|---|---|---|
| Formato y peso de la imagen | PNG o JPEG, hasta 500 KB | Federica |
| Valores de los topes | De 0 a 100 unidades y de 0 a 20 préstamos | Federica |
| Modelo del log | Entidad propia | Federica |
| Intento de aprobación sin unidades | Dos entradas: intento del Supervisor y rechazo del Sistema | Federica y Franco |
| Frecuencia del aviso de vencido | Al ingresar, si sigue vencido y no hay otro sin leer | Franco |
| Lista de feriados | Definir si sigue en `Program.cs` | Franco |
| Interpretación de "Realizar préstamos" | Sin operación propia: el préstamo se activa al aprobar o asignar (foro O2, §2.4) | Franco |
| Catálogos eliminados en "Mis solicitudes" | Se muestran con estado y fechas, sin navegar al catálogo (foro O2, §2.2) | Franco |
| Formato y columnas de exportación | XLSX con dos hojas y dos CSV, con las mismas columnas | Matías |
| Catálogos eliminados en la exportación | Incluirlos, como dice el foro | Matías |
| Librería XLSX | Investigarla y documentar nombre y versión | Matías |
| Ciclo de vida del `DbContext` | Scoped, como el ejemplo del curso | Matías |
| Número de serie único | En todo el sistema (confirmado por el foro) | Matías |
| Herencia | Por jerarquía en `TipoUsuario`, `Movimiento` y `CondicionDevolucion` | Cada dueño |
| Carga de relaciones y test doubles | Cada repositorio lo justifica | Cada dueño |
| DTO entre servicios y UI | Revisar si se mantiene no usarlos | Los tres |
| Ubicación de scripts y respaldos | Indicarla en la sección Instalación | Franco y Matías |

Cuando una PR implementa una de estas decisiones, la descripción lo dice en "Por qué", para pasarlo después al documento.

## Preguntas que el equipo subió al foro

| # | Pregunta | Estado |
|---|---|---|
| 1 | ¿El `DbContext` y el mapeo cuentan como desarrollo manual? | Respondida: el repositorio manual incluye su `DbSet`, su mapeo y sus migraciones (foro O2, §2.2). |
| 2 | ¿El root se crea al iniciar o viene en los scripts? ¿El respaldo vacío lo incluye? | Parcial: root puede crearse desde el código; el respaldo vacío es solo estructura (foro O2, §2.1). |
| 3 | ¿"Supervisor del centro de equipamientos" significa Funcionario del centro? | Sin respuesta. Se asume que sí, y hay que documentarlo. |
| 4 | Préstamo solicitado en octubre y aprobado en noviembre, ¿sale al exportar noviembre? | Respondida: no. Los préstamos se filtran por fecha de solicitud (foro O2, §2.7, corrección del 28/10). |
| 5 | Si un usuario supera el máximo en un catálogo, ¿puede pedir en otro? | Respondida: sí, el tope es por catálogo (ejemplo validado en foro O2, §2.1). |
| 6 | ¿Un préstamo aprobado sin entregar impide eliminar el catálogo? | Sin respuesta completa. En la práctica es un préstamo activo, así que lo impide. |
| 7 | ¿Los tipos y unidades de un catálogo eliminado se ven en consultas o en el historial? | Parcial: no se consultan, pero sí se exportan. |
