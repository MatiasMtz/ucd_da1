# Foro del Obligatorio 2

Respuestas del docente Juan Andrés Molinolo en los foros por requerimiento del Obligatorio 2 (letra del 8/10/2026; el foro cerró el 5/11/2026 a las 21:00). Tienen prioridad sobre la letra cuando la contradicen o la completan. Siguen vigentes las respuestas del Obligatorio 1 (`obligatorio-1.md`), salvo lo que se corrige acá.

## 2.1 Modificar tipo de usuario

### Alcance
- Solo se modifican los seis tipos predeterminados. No se crean ni se eliminan tipos.
- No se cambia el nombre ni los permisos de un tipo, solo lo que pide la letra: descripción, imagen y topes. "Eviten complicarse más."

### Descripción
- Es del tipo de usuario, no de cada usuario. Es **obligatoria** (máximo 100 caracteres, por la letra).
- Viene precargada para cada tipo, como parte de los datos de prueba.

### Imagen
- Cada tipo trae una imagen precargada en los datos de prueba. El Administrador puede reemplazarla.
- Formatos y peso máximo: decisión del equipo, **a documentar** (qué formatos, por qué y qué límite, sabiendo que se guarda en base64 en la base).

### Topes (máximo de unidades por catálogo y de préstamos concurrentes)
- Alcanza con configurarlos para Docente y Estudiante. Sin permisos, Funcionario y Supervisor no piden préstamos.
- El Administrador sigue sin límites, como en la primera entrega.
- Valores permitidos (si admite 0, mínimo, máximo): decisión del equipo, **a documentar**.
- El máximo de unidades es un único valor por tipo de usuario, igual para todos los catálogos.

### Cómo se controla el máximo de unidades (confirmado)
- Por catálogo y de forma **acumulada**, ya no por préstamo como en la primera entrega.
- Al solicitar: unidades asignadas en préstamos activos de ese catálogo + unidades pedidas ≤ máximo del tipo.
- Las solicitudes pendientes **no suman unidades**, pero **sí cuentan** para el máximo de préstamos concurrentes.
- Ejemplo validado, Estudiante con máximo 2 y un préstamo activo de 2 notebooks de "Electrónica":
  - Pide 1 proyector de Electrónica → se rechaza (2 + 1 = 3 > 2).
  - Pide 1 microscopio de Biotecnología → se permite (0 + 1 = 1).

### Bajar un tope con préstamos en curso
- No hay revisión retroactiva: el cambio rige hacia adelante.
- Los préstamos activos se mantienen con sus unidades.
- Las solicitudes pendientes siguen en Solicitado. El tope nuevo se evalúa al aprobar y, si no se cumple, se rechaza.
- Mientras el usuario esté por encima del nuevo máximo, no puede generar solicitudes nuevas.

### Datos de prueba
- Un seed en C# o con `HasData` cuenta como datos embebidos en el código y **no se permite**. Los datos de prueba vienen de un script `.sql` o de un respaldo de la base.
- Excepción: el usuario **root** puede seguir creándose desde el código.
- Se recomienda cargar todo desde los scripts (tipos de usuario, descripciones, imágenes, etc.).

### Respaldos de la base
- El respaldo "vacío" es solo estructural: las tablas sin datos.
- Los dos respaldos (vacío y con datos) van **en el repositorio**, junto con el código y la app compilada, para levantar el sistema desde el release.
- En Gestión va solo la documentación en PDF, que no puede ir en el repo. Se puede sumar una copia de los respaldos al zip, pero no es necesario.
- En la sección Instalación de la documentación se indica dónde están los scripts.

## 2.2 / 2.3 Gestión del catálogo, consultas, inventario y movimientos

### Repositorios con EF hechos a mano
- El repositorio manual incluye la clase repositorio y sus tests, su parte del `DbContext` (`DbSet` y mapeo en `OnModelCreating`) y sus migraciones.

### Catálogos eliminados (eliminación lógica)
- No hay reactivación, ni siquiera al crear un catálogo con el mismo nombre.
- El nombre no queda reservado: se puede crear otro catálogo con el nombre de uno eliminado, como catálogo nuevo.
- No se pueden modificar los tipos ni las unidades de un catálogo eliminado.
- Un catálogo eliminado oculta su contenido y no se consulta (inventario, tipos, unidades, historial del catálogo), sin importar el rol.
- Excepción: sus préstamos y devoluciones sí salen en la exportación (§2.7).

### "Mis solicitudes" con catálogos eliminados
- Los préstamos de un catálogo eliminado **siguen apareciendo** en "Mis solicitudes": es el registro personal del usuario, no una consulta al catálogo.
- Se muestra el préstamo con su estado y fechas, sin acceso a navegar el catálogo desde ahí. **Documentar el criterio.**

### Tipos de equipamiento
- No se pueden mover tipos entre catálogos.
- No hace falta que los nombres de tipo sean únicos dentro de un catálogo. El mismo nombre en otro catálogo es otro tipo (letra).

### Unidades físicas
- La identificación institucional es **única en todo el sistema**, no solo en su catálogo (reconfirmado).
- El número de serie también es único en todo el sistema.

### Consultas
- Simplificar: el usuario elige un catálogo y todos los resultados se filtran a ese catálogo. Así no hace falta mostrar el catálogo como columna.

## 2.4 Préstamos

### Estados
- No existe el estado Aprobado. Al aprobar y asignar unidades, el préstamo pasa directo a **Activo**.
- Estados efectivos: Solicitado, Rechazado, Activo y Devuelto. Los datos de prueba piden "un préstamo en cada estado para un Estudiante".
- Un préstamo tiene un único tipo de equipamiento, como en la primera entrega.

### Selección de catálogo
- Es válido elegir el catálogo al consultar y pedir desde ahí un tipo de ese catálogo, si el catálogo se ve claro en la pantalla de solicitud.
- Para el ítem del video "intentar mezclar unidades de catálogos distintos" alcanza con mostrar que la interfaz lo impide, pero la regla **también se valida en la lógica de negocio**.

### Rol del Funcionario
- No hay paso de entrega física: el Funcionario no confirma nada.
- Al aprobar o asignar: préstamo → Activo, unidades → Prestadas y se registra el movimiento de Préstamo, todo en el mismo momento.
- Se puede mantener una lista de solo lectura de préstamos para que el Funcionario elija cuál devolver.
- El permiso "Realizar préstamos" no necesita una operación propia en esta entrega. **Documentar cómo se interpretó.**

### Flujo de solicitud y aprobación
- Si fallan las validaciones iniciales, no se guarda el préstamo ni ningún movimiento.
- Tipo sin aprobación previa:
  - Con unidades: se asignan y pasa a Activo. Se registran la Solicitud y un movimiento de Préstamo por unidad.
  - Sin unidades: se guarda como Rechazado con motivo. Se registran la Solicitud y el Rechazo.
- Tipo con aprobación previa: queda Solicitado. El Supervisor o el Administrador aprueba (asigna unidades y pasa a Activo) o rechaza con motivo. Se registra quién decidió.
- **Corrección:** si al aprobar no hay unidades, el préstamo pasa a **Rechazado**; no queda en Solicitado.

### Rechazo automático al aprobar sin unidades
- No se obliga al Supervisor a escribir un motivo: el sistema genera uno (por ejemplo, "Sin unidades disponibles al momento de la aprobación").
- El movimiento de rechazo se atribuye al **Sistema**, no al Supervisor, que intentó aprobar.
- Sería más claro que el Supervisor figure como quien intentó aprobar (por ejemplo, en el log). Cómo registrarlo es decisión de diseño, **a documentar**.
- Es correcto guardar como Rechazados los rechazos automáticos, al solicitar y al aprobar.
- Las operaciones automáticas pueden no tener usuario aprobador o rechazador ("cuando corresponda").

## 2.5 Notificaciones

- Alcanza con mostrarlas al iniciar sesión: el sistema lo usa una persona a la vez.
- Las de aprobado y rechazado siguen en la lista hasta que el usuario las marque como leídas, aunque entre varias veces.
- Los rechazos automáticos por falta de unidades también notifican "rechazado".
- Vencido marcado como leído: deja de mostrarse, pero si el préstamo sigue vencido puede generarse otra en un próximo ingreso. La frecuencia la decide el equipo: lo más simple posible y **documentado**.
- Si el préstamo vencido se devuelve con la notificación sin leer, conviene que siga hasta que el usuario la marque como leída.

## 2.6 Log de auditoría

### Qué se registra
- Préstamos: una entrada por acción (solicitud, aprobación, rechazo, activación y devolución; no olvidar la devolución).
- Usuarios: autorregistro, alta por un Administrador, cambio de tipo y desactivación.
- Unidades: una entrada por préstamo y acción, no una por unidad. El detalle por unidad ya está en el historial de movimientos.

### Quién figura
- Solo quien ejecuta la acción: el Administrador que crea la cuenta, el Supervisor que aprueba, el Funcionario que registra la devolución.
- En acciones automáticas puede figurar "Sistema".

### Implementación
- No hace falta una entidad aparte: puede armarse con los movimientos del historial y los registros de usuarios. Es decisión de diseño.
- El log pide timestamp ISO-8601, usuario y acción, y debe cubrir préstamos en todos sus estados y los registros de usuarios.

## 2.7 Exportación del histórico (CSV y XLSX)

### Qué se exporta (corrección: vale la respuesta del 28/10, no la del 21/10)
- Los **préstamos** cuya **fecha de solicitud** cae en el período.
- Las **devoluciones** cuya **fecha de registro** cae en el período.
- Una fila por préstamo y una por devolución. **No** se exportan los movimientos del historial uno por uno, ni una fila por unidad.
- Ejemplo: préstamo solicitado en octubre y devuelto en noviembre → al exportar noviembre sale la devolución, pero no el préstamo.
- Los extremos se incluyen (el día completo de inicio y de fin).
- Todos los catálogos juntos, con el catálogo como columna. Filtrar por catálogo es un extra opcional.
- Se incluyen los catálogos eliminados. **Documentar el criterio.**

### Datos y archivos
- No hay columnas mínimas: incluir lo necesario para entender cada registro (fecha y hora, solicitante, quién aprobó o rechazó, unidad, tipo, estado, etc.). **Documentar el criterio.**
- CSV y XLSX tienen la misma información.
- Un archivo (XLSX con una hoja para préstamos y otra para devoluciones) o archivos separados, a criterio del equipo. Tienen que estar los dos.

## Documentación: diagramas y TDD

- Los diagramas de clases y de secuencia se hacen para las funcionalidades manuales de la primera entrega: Registro (RF2), Consultas al catálogo (RF5) y Préstamos (RF6).
- Se actualizan si cambiaron en esta entrega (por ejemplo, Préstamos ahora tiene catálogo y persistencia).
- La sección de TDD del Obligatorio 1 se mantiene y se actualiza igual.
- Los repositorios EF manuales de esta entrega no llevan esos diagramas.

## Despliegue

- Clase de despliegue en la ayudantía: martes 10/11/2026, de 19:30 a 21:30, virtual. Habrá otra presencial a coordinar.
- Herramientas: Vercel (frontend), Render (backend) y Azure SQL (base). Se recomienda ir: es importante para la defensa.

## Preguntas sin respuesta completa

- ¿Un préstamo aprobado y todavía no entregado impide eliminar el catálogo? (30/10). Como aprobar lo activa, en la práctica es un préstamo activo y lo impide.
- ¿Los tipos y unidades de un catálogo eliminado se ven en consultas o en el historial? (30/10). Respuesta parcial: no se consultan, pero sí se exportan.

## Qué hay que documentar (por indicación del foro)

- Formatos y peso máximo de la imagen del tipo de usuario (§2.1).
- Valores permitidos para los topes (§2.1).
- Cómo se muestran en "Mis solicitudes" los préstamos de catálogos eliminados (§2.2).
- Cómo se interpretó el permiso "Realizar préstamos" del Funcionario (§2.4).
- Cómo se registra en el log el intento de aprobación que termina en rechazo automático (§2.4).
- Frecuencia con que se regenera la notificación de préstamo vencido (§2.5).
- Cómo se arma el log de auditoría (§2.6).
- Formato, archivos y columnas de la exportación, e inclusión de los catálogos eliminados (§2.7).
- Dónde están los scripts y respaldos de la base, en la sección Instalación (§2.1).
