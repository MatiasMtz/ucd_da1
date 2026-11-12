-- Datos de prueba de UCD.
-- Requisito: correr antes 01-base-vacia.sql y NO haber arrancado la aplicación sobre esa base
-- (al arrancar crea el root y el tipo Administrador, y los Id de este script chocarían).
-- Todas las contraseñas son Clave1234, salvo la del root (Root1234).
-- Fechas pensadas para el 12/11/2026: hay préstamos activos, uno vencido, solicitudes pendientes,
-- rechazos manuales y automáticos, devoluciones con cada condición y un catálogo eliminado.

USE [UCD];
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;

IF EXISTS (SELECT 1 FROM [Usuarios]) OR EXISTS (SELECT 1 FROM [TiposUsuario])
BEGIN
    RAISERROR (N'La base ya tiene datos. Volvé a crearla con 01-base-vacia.sql antes de cargar los datos de prueba.', 16, 1);
    SET NOEXEC ON;
END;
GO

BEGIN TRANSACTION;

-- Tipos de usuario (TPH, discriminador Tipo). Los topes de los tipos sin préstamos son 0 y los del
-- Administrador no tienen límite (int.MaxValue), igual que en sus constructores.
SET IDENTITY_INSERT [TiposUsuario] ON;
INSERT INTO [TiposUsuario] ([Id], [Tipo], [Descripcion], [Imagen], [MaxUnidadesPorCatalogo], [MaxPrestamosConcurrentes]) VALUES
(1, N'Administrador', N'Acceso completo al sistema: usuarios, tipos de usuario, catálogos y préstamos.', NULL, 2147483647, 2147483647),
(2, N'Supervisor', N'Aprueba o rechaza las solicitudes de préstamo y gestiona los catálogos.', NULL, 0, 0),
(3, N'FuncionarioCentroEquipamiento', N'Gestiona el equipamiento y registra las devoluciones.', NULL, 0, 0),
(4, N'Docente', N'Docente de la universidad. Puede solicitar préstamos.', NULL, 40, 3),
(5, N'Estudiante', N'Estudiante de la universidad. Puede solicitar préstamos.', NULL, 2, 2),
(6, N'SinPermisos', N'Usuario autorregistrado a la espera de que un administrador le asigne un tipo.', NULL, 0, 0);
SET IDENTITY_INSERT [TiposUsuario] OFF;

-- Usuarios. Los DNI tienen dígito verificador válido.
SET IDENTITY_INSERT [Usuarios] ON;
INSERT INTO [Usuarios] ([Id], [Dni], [Nombre], [Apellido], [Email], [Contraseña], [DebeCambiarContraseña], [Activo], [TipoId]) VALUES
(1, N'11111111', N'Root', N'Sistema', N'root@ucd.edu.uy', N'Root1234', 0, 1, 1),
(2, N'20000012', N'Laura', N'Martínez', N'supervisor@ucd.edu.uy', N'Clave1234', 0, 1, 2),
(3, N'30000010', N'Carlos', N'Rodríguez', N'funcionario@ucd.edu.uy', N'Clave1234', 0, 1, 3),
(4, N'40000018', N'Ana', N'Gómez', N'docente@ucd.edu.uy', N'Clave1234', 0, 1, 4),
(5, N'41000025', N'Martín', N'Silva', N'msilva@ucd.edu.uy', N'Clave1234', 0, 1, 4),
(6, N'50000016', N'Sofía', N'Pérez', N'estudiante@ucd.edu.uy', N'Clave1234', 0, 1, 5),
(7, N'51000023', N'Diego', N'Fernández', N'dfernandez@ucd.edu.uy', N'Clave1234', 0, 1, 5),
(8, N'60000014', N'Lucía', N'Torres', N'nuevo@ucd.edu.uy', N'Clave1234', 0, 1, 6),
(9, N'52000030', N'Pablo', N'Núñez', N'pnunez@ucd.edu.uy', N'Clave1234', 0, 0, 5);
SET IDENTITY_INSERT [Usuarios] OFF;

-- Catálogos. "Laboratorio antiguo" está eliminado (eliminación lógica): no se consulta, pero su
-- préstamo devuelto sigue saliendo en la exportación.
SET IDENTITY_INSERT [Catalogos] ON;
INSERT INTO [Catalogos] ([Id], [Nombre], [EstaEliminado]) VALUES
(1, N'Electrónica', 0),
(2, N'Audiovisual', 0),
(3, N'Biotecnología', 0),
(4, N'Laboratorio antiguo', 1);
SET IDENTITY_INSERT [Catalogos] OFF;

-- Tipos de equipamiento. Categoria: 0 Computación, 1 Audiovisual, 2 Laboratorio, 3 Electrónica, 4 Accesorios.
-- Estado: 0 Activo, 1 Discontinuado.
SET IDENTITY_INSERT [TipoEquipamiento] ON;
INSERT INTO [TipoEquipamiento] ([Id], [Nombre], [Descripcion], [Categoria], [Estado], [DuracionMaximaDias], [AprobacionPrevia], [CatalogoId]) VALUES
(1, N'Notebook', N'Notebook de 14 pulgadas con cargador.', 0, 0, 5, 1, 1),
(2, N'Kit Arduino Uno', N'Placa Arduino Uno con cables, protoboard y sensores básicos.', 3, 0, 10, 0, 1),
(3, N'Multímetro digital', N'Multímetro con puntas de prueba.', 3, 0, 3, 0, 1),
(4, N'Proyector', N'Proyector Full HD con cable HDMI.', 1, 0, 2, 1, 2),
(5, N'Cámara réflex', N'Cámara réflex digital con lente 18-55 mm.', 1, 0, 3, 1, 2),
(6, N'Trípode', N'Trípode de aluminio para cámara.', 4, 0, 3, 0, 2),
(7, N'Microscopio óptico', N'Microscopio binocular con objetivos 4x, 10x, 40x y 100x.', 2, 0, 7, 1, 3),
(8, N'Centrífuga', N'Centrífuga de mesa para tubos de ensayo.', 2, 1, 5, 1, 3),
(9, N'Osciloscopio analógico', N'Osciloscopio de dos canales.', 3, 0, 5, 0, 4);
SET IDENTITY_INSERT [TipoEquipamiento] OFF;

-- Unidades físicas. Estado: 0 Disponible, 1 Prestada, 2 En mantenimiento, 3 Dada de baja.
SET IDENTITY_INSERT [UnidadFisica] ON;
INSERT INTO [UnidadFisica] ([Id], [Identificacion], [Ubicacion], [NumeroSerie], [Observaciones], [Estado], [TipoEquipamientoId]) VALUES
(1, N'NTB-0001', N'Depósito central, estante A', N'SN-NTB-1001', NULL, 1, 1),
(2, N'NTB-0002', N'Depósito central, estante A', N'SN-NTB-1002', NULL, 1, 1),
(3, N'NTB-0003', N'Depósito central, estante A', N'SN-NTB-1003', NULL, 0, 1),
(4, N'NTB-0004', N'Depósito central, estante A', N'SN-NTB-1004', NULL, 0, 1),
(5, N'ARD-0001', N'Laboratorio de electrónica', NULL, NULL, 1, 2),
(6, N'ARD-0002', N'Laboratorio de electrónica', NULL, NULL, 0, 2),
(7, N'ARD-0003', N'Laboratorio de electrónica', NULL, NULL, 0, 2),
(8, N'MUL-0001', N'Laboratorio de electrónica', N'SN-MUL-2001', NULL, 0, 3),
(9, N'MUL-0002', N'Laboratorio de electrónica', N'SN-MUL-2002', NULL, 0, 3),
(10, N'PRY-0001', N'Sala de audiovisuales', N'SN-PRY-3001', NULL, 0, 4),
(11, N'PRY-0002', N'Sala de audiovisuales', N'SN-PRY-3002', NULL, 0, 4),
(12, N'PRY-0003', N'Sala de audiovisuales', N'SN-PRY-3003', NULL, 0, 4),
(13, N'CAM-0001', N'Sala de audiovisuales', N'SN-CAM-4001', NULL, 0, 5),
(14, N'CAM-0002', N'Sala de audiovisuales', N'SN-CAM-4002', NULL, 0, 5),
(15, N'TRI-0001', N'Sala de audiovisuales', NULL, NULL, 0, 6),
(16, N'TRI-0002', N'Sala de audiovisuales', NULL, N'Una pata no traba', 2, 6),
(17, N'MIC-0001', N'Laboratorio de biología', N'SN-MIC-5001', NULL, 0, 7),
(18, N'MIC-0002', N'Laboratorio de biología', N'SN-MIC-5002', NULL, 0, 7),
(19, N'MIC-0003', N'Laboratorio de biología', N'SN-MIC-5003', N'Lente objetivo roto', 3, 7),
(20, N'CEN-0001', N'Laboratorio de biología', N'SN-CEN-6001', NULL, 0, 8),
(21, N'OSC-0001', N'Depósito central, estante C', N'SN-OSC-7001', N'Pantalla con ruido', 2, 9);
SET IDENTITY_INSERT [UnidadFisica] OFF;

-- Préstamos. La fecha esperada de devolución suma los días hábiles del tipo (sin sábados, domingos
-- ni feriados), como CalculadoraDiasHabiles.
--  1 Ana, 2 notebooks, aprobado por la Supervisora: activo y vencido (esperada 09/11).
--  2 Sofía, 1 kit Arduino, sin aprobación previa: activo.
--  3 Martín, 1 proyector: pendiente de aprobación.
--  4 Sofía, 1 microscopio: pendiente. Sofía queda en su tope de 2 préstamos concurrentes.
--  5 Diego, 1 cámara: rechazado por la Supervisora.
--  6 Ana, 1 multímetro: devuelto sin observaciones.
--  7 Martín, 2 trípodes: devuelto, uno dañado.
--  8 Diego, 1 osciloscopio del catálogo eliminado: devuelto con fallas antes de eliminar el catálogo.
--  9 Martín, 3 multímetros: rechazado por el Sistema (solo hay 2 unidades).
SET IDENTITY_INSERT [Prestamos] ON;
INSERT INTO [Prestamos] ([Id], [SolicitanteId], [TipoEquipamientoId], [Cantidad], [FechaInicio], [FechaEsperadaDevolucion], [Estado], [ResolutorId], [MotivoRechazo]) VALUES
(1, 4, 1, 2, '2026-11-02T09:15:00', '2026-11-09T00:00:00', N'Activo', 2, NULL),
(2, 6, 2, 1, '2026-11-10T14:00:00', '2026-11-24T00:00:00', N'Activo', NULL, NULL),
(3, 5, 4, 1, '2026-11-11T10:30:00', '2026-11-13T00:00:00', N'Solicitado', NULL, NULL),
(4, 6, 7, 1, '2026-11-11T16:00:00', '2026-11-20T00:00:00', N'Solicitado', NULL, NULL),
(5, 7, 5, 1, '2026-10-20T09:00:00', '2026-10-23T00:00:00', N'Rechazado', 2, N'Las cámaras están reservadas para la jornada de puertas abiertas'),
(6, 4, 3, 1, '2026-10-05T10:00:00', '2026-10-08T00:00:00', N'Devuelto', NULL, NULL),
(7, 5, 6, 2, '2026-10-14T11:00:00', '2026-10-19T00:00:00', N'Devuelto', NULL, NULL),
(8, 7, 9, 1, '2026-10-01T10:00:00', '2026-10-08T00:00:00', N'Devuelto', NULL, NULL),
(9, 5, 3, 3, '2026-11-04T08:45:00', '2026-11-09T00:00:00', N'Rechazado', NULL, N'Solicitud rechazada: no hay unidades suficientes disponibles (solicitadas: 3, disponibles: 2)');
SET IDENTITY_INSERT [Prestamos] OFF;

INSERT INTO [PrestamoUnidadFisica] ([PrestamoId], [UnidadesAsignadasId]) VALUES
(1, 1), (1, 2),
(2, 5),
(6, 8),
(7, 15), (7, 16),
(8, 21);

-- Devoluciones, con un detalle por unidad y su condición (TPH, discriminador Tipo).
SET IDENTITY_INSERT [Devoluciones] ON;
INSERT INTO [Devoluciones] ([Id], [PrestamoId], [RegistradorId], [FechaHora]) VALUES
(1, 6, 3, '2026-10-07T15:00:00'),
(2, 7, 3, '2026-10-16T17:00:00'),
(3, 8, 3, '2026-10-06T14:00:00');
SET IDENTITY_INSERT [Devoluciones] OFF;

SET IDENTITY_INSERT [DetalleDevolucion] ON;
INSERT INTO [DetalleDevolucion] ([Id], [DevolucionId], [UnidadId], [Observaciones]) VALUES
(1, 1, 8, NULL),
(2, 2, 15, NULL),
(3, 2, 16, N'Una pata no traba'),
(4, 3, 21, N'Pantalla con ruido');
SET IDENTITY_INSERT [DetalleDevolucion] OFF;

SET IDENTITY_INSERT [CondicionDevolucion] ON;
INSERT INTO [CondicionDevolucion] ([Id], [DetalleDevolucionId], [Tipo]) VALUES
(1, 1, N'CondicionSinObservaciones'),
(2, 2, N'CondicionSinObservaciones'),
(3, 3, N'CondicionDañada'),
(4, 4, N'CondicionConFallas');
SET IDENTITY_INSERT [CondicionDevolucion] OFF;

-- Historial de movimientos (TPH, discriminador Tipo). Uno por solicitud, aprobación y rechazo, y uno por
-- unidad al prestar y al devolver. ResolutorId NULL es el Sistema.
SET IDENTITY_INSERT [Movimientos] ON;
INSERT INTO [Movimientos] ([Id], [Tipo], [FechaHora], [PrestamoId], [ResolutorId], [UnidadId]) VALUES
(1, N'Solicitud', '2026-10-01T10:00:00', 8, NULL, NULL),
(2, N'Prestamo', '2026-10-01T10:00:00', 8, NULL, 21),
(3, N'Solicitud', '2026-10-05T10:00:00', 6, NULL, NULL),
(4, N'Prestamo', '2026-10-05T10:00:00', 6, NULL, 8),
(5, N'Devolucion', '2026-10-06T14:00:00', 8, NULL, 21),
(6, N'Devolucion', '2026-10-07T15:00:00', 6, NULL, 8),
(7, N'Solicitud', '2026-10-14T11:00:00', 7, NULL, NULL),
(8, N'Prestamo', '2026-10-14T11:00:00', 7, NULL, 15),
(9, N'Prestamo', '2026-10-14T11:00:00', 7, NULL, 16),
(10, N'Devolucion', '2026-10-16T17:00:00', 7, NULL, 15),
(11, N'Devolucion', '2026-10-16T17:00:00', 7, NULL, 16),
(12, N'Solicitud', '2026-10-20T09:00:00', 5, NULL, NULL),
(13, N'Rechazo', '2026-10-20T12:00:00', 5, 2, NULL),
(14, N'Solicitud', '2026-11-02T09:15:00', 1, NULL, NULL),
(15, N'Aprobacion', '2026-11-02T11:00:00', 1, 2, NULL),
(16, N'Prestamo', '2026-11-02T11:00:00', 1, 2, 1),
(17, N'Prestamo', '2026-11-02T11:00:00', 1, 2, 2),
(18, N'Solicitud', '2026-11-04T08:45:00', 9, NULL, NULL),
(19, N'Rechazo', '2026-11-04T08:45:00', 9, NULL, NULL),
(20, N'Solicitud', '2026-11-10T14:00:00', 2, NULL, NULL),
(21, N'Prestamo', '2026-11-10T14:00:00', 2, NULL, 5),
(22, N'Solicitud', '2026-11-11T10:30:00', 3, NULL, NULL),
(23, N'Solicitud', '2026-11-11T16:00:00', 4, NULL, NULL);
SET IDENTITY_INSERT [Movimientos] OFF;

-- Notificaciones de aprobación y rechazo. Las de vencimiento las genera la aplicación al ingresar
-- (Ana tiene el préstamo 1 vencido).
SET IDENTITY_INSERT [Notificaciones] ON;
INSERT INTO [Notificaciones] ([Id], [Tipo], [FechaHora], [PrestamoId], [Leida]) VALUES
(1, N'NotificacionRechazo', '2026-10-20T12:00:00', 5, 1),
(2, N'NotificacionAprobacion', '2026-11-02T11:00:00', 1, 0),
(3, N'NotificacionRechazo', '2026-11-04T08:45:00', 9, 0);
SET IDENTITY_INSERT [Notificaciones] OFF;

-- Log de auditoría: una entrada por acción, con quien la ejecuta. EjecutorId NULL es el Sistema.
SET IDENTITY_INSERT [RegistrosAuditoria] ON;
INSERT INTO [RegistrosAuditoria] ([Id], [FechaHora], [EjecutorId], [Accion]) VALUES
(1, '2026-09-28T09:00:00', 1, N'Alta de usuario'),
(2, '2026-09-28T09:05:00', 1, N'Alta de usuario'),
(3, '2026-09-28T09:10:00', 1, N'Alta de usuario'),
(4, '2026-09-28T09:15:00', 1, N'Alta de usuario'),
(5, '2026-09-29T18:20:00', 6, N'Autorregistro de usuario'),
(6, '2026-09-29T18:40:00', 7, N'Autorregistro de usuario'),
(7, '2026-09-29T19:00:00', 9, N'Autorregistro de usuario'),
(8, '2026-09-30T08:30:00', 1, N'Cambio de tipo de usuario'),
(9, '2026-09-30T08:32:00', 1, N'Cambio de tipo de usuario'),
(10, '2026-09-30T08:34:00', 1, N'Cambio de tipo de usuario'),
(11, '2026-10-01T10:00:00', 7, N'Solicitud de préstamo'),
(12, '2026-10-01T10:00:00', NULL, N'Activación de préstamo'),
(13, '2026-10-05T10:00:00', 4, N'Solicitud de préstamo'),
(14, '2026-10-05T10:00:00', NULL, N'Activación de préstamo'),
(15, '2026-10-06T14:00:00', 3, N'Devolución de préstamo'),
(16, '2026-10-07T15:00:00', 3, N'Devolución de préstamo'),
(17, '2026-10-14T11:00:00', 5, N'Solicitud de préstamo'),
(18, '2026-10-14T11:00:00', NULL, N'Activación de préstamo'),
(19, '2026-10-16T17:00:00', 3, N'Devolución de préstamo'),
(20, '2026-10-20T09:00:00', 7, N'Solicitud de préstamo'),
(21, '2026-10-20T12:00:00', 2, N'Rechazo de préstamo'),
(22, '2026-10-30T10:00:00', 1, N'Desactivación de usuario'),
(23, '2026-11-02T09:15:00', 4, N'Solicitud de préstamo'),
(24, '2026-11-02T11:00:00', 2, N'Aprobación de préstamo'),
(25, '2026-11-02T11:00:00', 2, N'Activación de préstamo'),
(26, '2026-11-04T08:45:00', 5, N'Solicitud de préstamo'),
(27, '2026-11-04T08:45:00', NULL, N'Rechazo de préstamo'),
(28, '2026-11-10T14:00:00', 6, N'Solicitud de préstamo'),
(29, '2026-11-10T14:00:00', NULL, N'Activación de préstamo'),
(30, '2026-11-11T10:30:00', 5, N'Solicitud de préstamo'),
(31, '2026-11-11T16:00:00', 6, N'Solicitud de préstamo'),
(32, '2026-11-12T08:00:00', 8, N'Autorregistro de usuario');
SET IDENTITY_INSERT [RegistrosAuditoria] OFF;

COMMIT TRANSACTION;
GO

SET NOEXEC OFF;
GO
