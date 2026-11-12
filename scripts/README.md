# Scripts de la base de datos

| Script | Qué hace |
|---|---|
| `01-base-vacia.sql` | Crea la base `UCD` y todas sus tablas, sin datos. Registra las migraciones en `__EFMigrationsHistory`, así la aplicación no vuelve a aplicarlas. |
| `02-datos-de-prueba.sql` | Carga los datos de prueba: tipos de usuario, usuarios, catálogos, tipos de equipamiento, unidades, préstamos en todos sus estados, devoluciones, historial, notificaciones y log de auditoría. |

`01-base-vacia.sql` se genera con:

```bash
dotnet ef migrations script --idempotent --project src/UCD.Persistencia --startup-project src/UCD.Web -o scripts/01-base-vacia.sql
```

## Cómo cargarlos

Con la base levantada (`docker compose up -d`):

```bash
sqlcmd -S localhost,1433 -U sa -P 'Ucd2026!Pass' -C -i scripts/01-base-vacia.sql
sqlcmd -S localhost,1433 -U sa -P 'Ucd2026!Pass' -C -i scripts/02-datos-de-prueba.sql
```

También se pueden abrir y ejecutar desde DBeaver u otro cliente.

`02-datos-de-prueba.sql` se corre sobre una base recién creada, **antes** de arrancar la aplicación: al arrancar, la aplicación crea el usuario root y el tipo Administrador, y los Id fijos del script chocarían. Si la base ya tiene datos, el script se detiene sin cargar nada. Para empezar de cero: `docker compose down -v` y `docker compose up -d`.

## Cuentas de los datos de prueba

| Tipo | Correo | Contraseña |
|---|---|---|
| Administrador (root) | `root@ucd.edu.uy` | `Root1234` |
| Supervisor | `supervisor@ucd.edu.uy` | `Clave1234` |
| Funcionario del centro | `funcionario@ucd.edu.uy` | `Clave1234` |
| Docente | `docente@ucd.edu.uy` | `Clave1234` |
| Docente | `msilva@ucd.edu.uy` | `Clave1234` |
| Estudiante | `estudiante@ucd.edu.uy` | `Clave1234` |
| Estudiante | `dfernandez@ucd.edu.uy` | `Clave1234` |
| Sin permisos (autorregistrado) | `nuevo@ucd.edu.uy` | `Clave1234` |
| Estudiante desactivado | `pnunez@ucd.edu.uy` | `Clave1234` |

## Qué hay para probar

- **Docente (Ana):** un préstamo activo de 2 notebooks, vencido; al ingresar recibe la notificación de vencimiento.
- **Supervisor:** dos solicitudes pendientes (proyector de Martín y microscopio de Sofía).
- **Estudiante (Sofía):** está en su tope de 2 préstamos concurrentes; una solicitud nueva se rechaza.
- **Funcionario:** dos préstamos activos para registrar su devolución.
- **Rechazos:** uno manual de la Supervisora (cámara) y uno automático del Sistema por falta de unidades (multímetros).
- **Devoluciones:** sin observaciones, con una unidad dañada y con fallas; las unidades dañadas o con fallas quedan en mantenimiento.
- **Catálogo eliminado:** "Laboratorio antiguo" no aparece en la aplicación, pero su préstamo devuelto sale en la exportación de octubre.
- **Tipo discontinuado:** la centrífuga de Biotecnología no se puede solicitar.
