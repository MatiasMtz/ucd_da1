# AGENTS.md — tests

Pruebas con MSTest 4.0.2. Hay un proyecto de tests por cada capa con lógica:
`UCD.Dominio.Tests`, `UCD.Servicios.Tests` y `UCD.Persistencia.Tests`. Cada archivo de
test está en la misma carpeta relativa que la clase que prueba.

## Comandos

```bash
dotnet test UCD.sln
dotnet test tests/UCD.Dominio.Tests
dotnet test tests/UCD.Servicios.Tests
dotnet test tests/UCD.Persistencia.Tests
```

## Cómo se escribe un test

- Nombre `Metodo_Escenario_ResultadoEsperado`, por ejemplo
  `ActualizarTopes_SolicitanteSinPermiso_LanzaUsuarioNoAutorizadoExcepcion`.
- Arrange, Act y Assert separados por líneas en blanco, sin comentarios. Un solo
  comportamiento verificado por test.
- Excepciones con `Assert.ThrowsExactly<T>(() => ...)`. No uses `try/catch` ni
  `[ExpectedException]`.
- Para colecciones, `Assert.Contains`, `Assert.HasCount` y `Assert.IsEmpty`.
- Datos repetidos como constantes con nombre y objetos válidos con métodos privados
  `Crear*` en la clase de test.
- Estado compartido solo en `[TestInitialize]`. Nada de campos `static` mutables.
- Fechas fijas (`new DateTime(2026, 10, 5)`) y, en servicios, `RelojFake`. Nunca
  `DateTime.Now`, `Random`, red ni archivos.
- En `UCD.Servicios.Tests`, los repositorios se reemplazan por los fakes de `Fakes/`.
  Un fake nuevo se llama `<Interfaz sin la I>Fake` y expone lo que el test necesita
  verificar.

## TDD

Un test nuevo se commitea en rojo (`RED:`) antes del código que lo hace pasar
(`GREEN:`). No agregues tests nuevos en un commit `REFACTOR:` y no marques tests con
`[Ignore]`.
