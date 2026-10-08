---
name: respuestas-foro
description: Respuestas oficiales del docente en el foro del Obligatorio 1 de DA1 (UCD) que aclaran o completan la letra, por RF — permisos del Administrador (RF1), registro y contraseña (RF2-3), catálogo, tipos de equipamiento y unidades físicas (RF4), consultas al catálogo (RF5), préstamos, días hábiles, fecha esperada de devolución y asignación de unidades (RF6), devoluciones (RF8), inventario (RF9) e historial de movimientos (RF10), más la lista de cosas que hay que documentar. Usar SIEMPRE que se mencione el foro, al docente, la letra o la consigna; antes de implementar o testear una regla de negocio o validación de un RF (quién puede hacer qué, qué estado se permite, qué se valida al solicitar, aprobar o devolver); al diseñar o tocar Usuario, TipoEquipamiento, UnidadFisica, Prestamo, CalculadoraDiasHabiles o cualquier Servicio*; cuando la letra sea ambigua o no cubra un caso; al escribir la documentación o las decisiones de diseño; y al revisar si una implementación, un test o una PR respeta lo aclarado en el foro.
---

# Respuestas del foro — Obligatorio 1 DA1

Respuestas del docente Juan Andrés Molinolo en el foro del curso, recopiladas hasta el 29/09/2026. **Complementan la letra**: si una respuesta del foro y la letra parecen chocar, gana el foro (es la aclaración posterior), y hay que señalarlo.

## Cómo usar estas respuestas

- Al citar una regla, indicar que viene del foro (`foro, §6`), para distinguirla de la letra y de las decisiones del equipo.
- Si la pregunta no está cubierta acá, **decirlo**: no inventar una respuesta del foro ni presentar una suposición como si lo fuera. Ofrecer la opción razonable como decisión de diseño a documentar.
- Cuando el foro dice "depende de la implementación" o "hay que documentarlo", la decisión es del equipo: proponer opciones, no imponer una, y recordar que va en la documentación (ver "Qué hay que documentar").
- Si aparece una respuesta nueva del foro, agregarla en la sección del RF que corresponde, con la fecha si se conoce.

## 1. Usuarios, tipos y permisos

- ¿Un Administrador puede desactivarse a sí mismo? → **No.**
- ¿Un Administrador puede cambiar su propio tipo de usuario? → **No.**
- ¿Un Administrador puede reactivar usuarios desactivados? → **Sí.**
- ¿Qué significa "realizar préstamos" para el Funcionario? → Hacer efectiva la **entrega** de las unidades desde el Centro de Equipamiento, una vez que el préstamo fue solicitado (y aprobado, si corresponde). La solicitud la hace siempre el Docente o el Estudiante. El Funcionario **no** crea préstamos en nombre de otros. (Se repitió en el foro de Préstamos y el docente remitió a esta respuesta.)

## 2–3. Registro, ingreso y contraseña

- Si un usuario desactivado intenta autorregistrarse, ¿se lo reactiva o se le niega? → **Se le niega.** Un usuario desactivado bloquea el registro.
- En el autorregistro, ¿la contraseña cumple los mismos requisitos que al cambiarla (mínimo 8 caracteres, mayúscula, minúscula y número)? → **Sí, siempre.** (Misma respuesta en dos foros distintos.)

## 4. Catálogo de equipamiento y unidades físicas

- Al crear un tipo de equipamiento, ¿"aprobación previa" arranca en true y el estado en activo? → **Depende de la implementación** de cada equipo.
- ¿Una unidad física nueva se crea siempre "disponible"? → Asunción válida, pero **hay que documentarla**.
- ¿Qué campos incluye "modificar tipo de equipamiento"? → Nombre, descripción, duración máxima, aprobación y categoría. El **estado no** se modifica ahí: se cambia con la acción "discontinuar". Ningún otro campo queda excluido.
- ¿Se puede reactivar un tipo discontinuado? → **Sí.**
- ¿Una unidad en mantenimiento puede volver a "disponible"? ¿Quién? → **Sí**, la letra no lo restringe. Lo pueden hacer el **Supervisor** y el **Funcionario**.
- ¿Debe existir un catálogo único predeterminado? → Depende de cómo lo modelen. Si el catálogo es una entidad, tiene sentido que haya uno predeterminado.

## 5. Consultas al catálogo

- ¿Quién ve los tipos discontinuados? → Docentes y Estudiantes ven **solo los activos**. El filtro por estado (activos y discontinuados) es para el **Supervisor** y el **Administrador**.
- Detalles de la búsqueda:
  - Los filtros que menciona la letra alcanzan.
  - Qué información mostrar depende de la interfaz (por ejemplo, tabla con atributos clave y vista de detalle con el resto).
  - No se exige un orden particular; se puede definir uno, pero **hay que documentarlo**.
- ¿Qué devuelve la consulta y qué cuenta como disponible?
  - Son **dos consultas distintas**: el catálogo (tipos de equipamiento) y las unidades físicas disponibles. Pueden mostrarse en una misma vista, pero conceptualmente van separadas.
  - "Disponible" es solo la unidad en estado disponible **en ese momento**; no se considera la disponibilidad futura.
  - Sin filtro se listan todos los tipos activos, **incluso los que tienen 0 unidades disponibles**.

## 6. Préstamos

- Días hábiles para la fecha esperada de devolución → Se aprobó el criterio propuesto por los estudiantes; **hay que documentarlo con su justificación**:
  1. Se cuenta desde el día siguiente al inicio.
  2. Si el inicio cae en un día no hábil, se empieza a contar desde el siguiente día hábil.
  3. El préstamo está en fecha hasta el final del día de la fecha esperada.
- Criterio para asignar automáticamente las unidades → La letra no lo define: es **decisión de diseño** (por ejemplo, ordenar por identificación institucional). **Hay que documentar** la que se use.
- ¿Se puede devolver el préstamo de un usuario desactivado o que perdió permisos? → **Sí.** La devolución la registra el Funcionario o el Supervisor con sus propios permisos. El estado y los permisos del solicitante solo se validan **al solicitar y al aprobar**.

## 9. Inventario

- ¿Quién consulta el inventario completo (disponibles, prestadas, en mantenimiento, dadas de baja)? → El **Funcionario**, el **Supervisor** y el **Administrador**. Docentes y Estudiantes solo consultan el catálogo y las unidades disponibles.

## 10. Registro histórico

- ¿Qué movimientos se registran? → **Todos**: solicitud, aprobación, rechazo, préstamo (cuando pasa a activo) y devolución.
- ¿Qué fecha y hora lleva cada movimiento?
  - El préstamo registra el momento en que **pasa a activo**, es decir, cuando se asignan las unidades.
  - La devolución registra la **fecha efectiva** que anota el Funcionario o el Supervisor.

## Qué hay que documentar (por indicación del foro)

- Estado inicial de las unidades físicas nuevas (§4).
- Orden de los resultados de búsqueda del catálogo (§5).
- Criterio de asignación automática de unidades (§6).
- Criterio de días hábiles y su justificación (§6).

Al revisar documentación o una PR que toque estos puntos, verificar que la decisión esté escrita y sea coherente con lo implementado.
