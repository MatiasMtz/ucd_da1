# AGENTS.md — UCD.Dominio

Entidades, reglas de negocio, excepciones de dominio e interfaces de repositorio.

## Reglas

- Este proyecto no referencia a ningún otro proyecto de la solución ni a Entity
  Framework. Si una entidad necesita algo de afuera, se declara una interfaz acá y se
  implementa en otra capa (por ejemplo, `IRepositorio*`).
- Toda regla de negocio va en la entidad que tiene la información para cumplirla
  (Experto). Los servicios no repiten estas validaciones.
- Las entidades validan su estado en el constructor y en cada método que lo modifica.
  Un objeto de dominio nunca queda en un estado inválido.
- Las excepciones heredan de `DominioExcepcion` (`Excepciones/`) y el mensaje está en
  español, pensado para mostrarse al usuario.
- Los comportamientos que varían según el tipo se resuelven con polimorfismo. Ejemplo:
  la jerarquía de `Usuarios/Tipos/TipoUsuario`, donde cada tipo define sus permisos y
  topes.
- Las interfaces de repositorio se nombran `IRepositorio<Concepto>` y viven en la
  carpeta del concepto.
- Las reglas del foro van en el dominio aunque la interfaz ya las impida. Por ejemplo:
  un préstamo no mezcla catálogos, los topes son acumulados por catálogo y los
  estados de `Prestamo` son Solicitado, Rechazado, Activo y Devuelto (no hay Aprobado).

## Pruebas

Cada clase pública tiene su test en `tests/UCD.Dominio.Tests`, en la misma carpeta
relativa. Toda validación nueva necesita un test que provoque esa excepción concreta.
