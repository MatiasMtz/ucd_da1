# AGENTS.md — UCD.Servicios

Casos de uso de la aplicación. Coordinan el dominio y los repositorios.

## Reglas

- Cada servicio expone una interfaz `IServicio<Concepto>` y depende solo de interfaces
  del dominio, que recibe por constructor (inversión de dependencias). Nunca referencia
  `UCD.Persistencia`.
- Las dependencias se validan en el constructor: un repositorio nulo lanza
  `RepositorioNuloExcepcion`.
- Toda operación que recibe un `solicitante` valida primero su permiso con
  `solicitante.TienePermiso(Permiso.X)` y lanza `UsuarioNoAutorizadoExcepcion` si no lo
  tiene. No se pregunta por el tipo concreto del usuario.
- El servicio coordina, no decide: valida el permiso, delega el cambio a la entidad y
  guarda con el repositorio. Las reglas de negocio quedan en el dominio.
- Las consultas no modifican ni guardan estado.
- La hora actual se obtiene de `IReloj` (`Tiempo/`), nunca de `DateTime.Now`.
- Las excepciones propias de la capa heredan de `ServicioExcepcion` (`Excepciones/`).

## Pruebas

Los tests están en `tests/UCD.Servicios.Tests` y usan los fakes de
`tests/UCD.Servicios.Tests/Fakes/`, nunca las implementaciones de Persistencia. Cada
operación nueva necesita, como mínimo, un test de solicitante sin permiso y uno del
camino feliz.
