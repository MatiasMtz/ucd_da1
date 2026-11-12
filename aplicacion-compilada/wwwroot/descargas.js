window.descargarArchivo = async (nombre, referencia) => {
    const contenido = await referencia.arrayBuffer();
    const url = URL.createObjectURL(new Blob([contenido]));
    const enlace = document.createElement("a");
    enlace.href = url;
    enlace.download = nombre;
    enlace.click();
    enlace.remove();
    URL.revokeObjectURL(url);
};
