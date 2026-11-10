import os
import re
import sys

CAPAS_CON_DISENO = ("src/UCD.Dominio/", "src/UCD.Servicios/", "src/UCD.Persistencia/")

SECCION_QUE_HACE = re.compile(r"^##\s+Qu[eé]\s+hace\s*$", re.IGNORECASE)
SECCION_POR_QUE = re.compile(r"^##\s+Por\s+qu[eé]\s*$", re.IGNORECASE)
SECCION_COHESION = re.compile(r"^###\s+Cohesi[oó]n\s+y\s+acoplamiento\s*$", re.IGNORECASE)
COMENTARIO_HTML = re.compile(r"<!--.*?-->", re.DOTALL)


def contenido_de(seccion, lineas):
    for indice, linea in enumerate(lineas):
        if seccion.match(linea.strip()):
            cuerpo = []
            for siguiente in lineas[indice + 1:]:
                if siguiente.lstrip().startswith("#"):
                    break
                cuerpo.append(siguiente)
            return "\n".join(cuerpo).strip()
    return None


def errores_de(descripcion, archivos):
    lineas = COMENTARIO_HTML.sub("", descripcion).splitlines()
    exigidas = [("## Qué hace", SECCION_QUE_HACE), ("## Por qué", SECCION_POR_QUE)]
    if any(archivo.startswith(CAPAS_CON_DISENO) for archivo in archivos):
        exigidas.append(("### Cohesión y acoplamiento", SECCION_COHESION))

    errores = []
    for titulo, seccion in exigidas:
        contenido = contenido_de(seccion, lineas)
        if contenido is None:
            errores.append(f"Falta la sección '{titulo}'.")
        elif not contenido:
            errores.append(f"La sección '{titulo}' está vacía.")
    return errores


def main():
    descripcion = os.environ.get("DESCRIPCION_PR") or ""
    archivos = [linea for linea in sys.stdin.read().splitlines() if linea]
    errores = errores_de(descripcion, archivos)
    for error in errores:
        print(f"::error::{error}")
    if errores:
        print("Usá el formato de .github/pull_request_template.md (ver AGENTS.md, 'Commits y pull requests').")
        sys.exit(1)
    print("La descripción tiene todas las secciones.")


if __name__ == "__main__":
    main()
