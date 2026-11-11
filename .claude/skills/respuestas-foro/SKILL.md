---
name: respuestas-foro
description: Respuestas oficiales del docente en los foros de los Obligatorios 1 y 2 de DA1 (UCD) que aclaran, corrigen o completan la letra. Obligatorio 2 — tipos de usuario (descripción, imagen, topes acumulados por catálogo), datos de prueba sin seed en C# ni HasData, respaldos vacío y con datos, repositorios EF manuales, catálogos y eliminación lógica, unicidad de id institucional y número de serie, préstamos sin estado Aprobado ni entrega, rechazo automático atribuido al Sistema, notificaciones, log de auditoría, exportación CSV/XLSX, diagramas y despliegue. Obligatorio 1 — permisos, registro y contraseña, catálogo, consultas, días hábiles, asignación de unidades, devoluciones, inventario e historial. Incluye la lista de decisiones que hay que documentar. Usar SIEMPRE que se mencione el foro, al docente, la letra o la consigna; antes de implementar o testear una regla de negocio o validación (quién puede hacer qué, qué estado se permite, qué se valida al solicitar, aprobar o devolver, qué se exporta o se notifica); al diseñar o tocar Usuario, TipoUsuario, Catalogo, TipoEquipamiento, UnidadFisica, Prestamo, Notificacion, Movimiento, el log, la exportación, los scripts SQL o cualquier Servicio* o Repositorio*; cuando la letra sea ambigua o no cubra un caso; al escribir la documentación o las decisiones de diseño; y al revisar si una implementación, un test o una PR respeta lo aclarado en el foro.
---

# Respuestas del foro — DA1 (UCD)

Respuestas del docente Juan Andrés Molinolo en los foros del curso. Complementan la letra: si el foro y la letra chocan, gana el foro, porque es la aclaración posterior, y hay que señalarlo.

| Archivo | Contenido |
|---|---|
| `obligatorio-2.md` | Foro de la entrega actual. **Leer primero.** |
| `obligatorio-1.md` | Foro de la primera entrega. Sigue vigente salvo lo que corrige el Obligatorio 2 (marcado con **[O2]**). |

## Cómo usar estas respuestas

- Buscar primero en `obligatorio-2.md` y después en `obligatorio-1.md`. Si una regla aparece en los dos, vale la del Obligatorio 2.
- Al citar una regla, indicar que viene del foro y de cuál (`foro O2, §2.4`), para distinguirla de la letra y de las decisiones del equipo.
- Si la pregunta no está cubierta, **decirlo**: no inventar una respuesta del foro ni presentar una suposición como si lo fuera. Ofrecer la opción razonable como decisión de diseño a documentar.
- Cuando el foro dice "depende de la implementación" o "hay que documentarlo", la decisión es del equipo: proponer opciones, no imponer una, y recordar que va en la documentación (sección "Qué hay que documentar" de cada archivo). Las decisiones ya tomadas por el equipo están en `agentes/flujo-de-trabajo.md`.
- Si aparece una respuesta nueva, agregarla en la sección que corresponde del archivo de su entrega, con la fecha si se conoce.
