using UCD.Dominio.Equipamiento;

namespace UCD.Web.Datos;

public static class DatosIniciales
{
    public static Catalogo CrearCatalogo()
    {
        var catalogo = new Catalogo { Nombre = "Centro de Equipamiento · Campus Centro" };

        catalogo.AgregarTipoEquipamiento(
            Crear("Notebook Lenovo ThinkPad T14", Categoria.Computacion, 7, "NTB", 8, 3, 1, 0));
        catalogo.AgregarTipoEquipamiento(
            Crear("Proyector Epson PowerLite", Categoria.Audiovisual, 3, "PRY", 3, 2, 1, 0));
        catalogo.AgregarTipoEquipamiento(
            Crear("Cámara digital Canon EOS", Categoria.Audiovisual, 5, "CAM", 0, 3, 1, 0));
        catalogo.AgregarTipoEquipamiento(
            Crear("Kit de Arduino para robótica", Categoria.Laboratorio, 10, "ARD", 11, 4, 0, 0));
        catalogo.AgregarTipoEquipamiento(
            Crear("Calculadora Casio fx-991", Categoria.Accesorios, 15, "CAL", 17, 3, 0, 0));

        return catalogo;
    }

    private static TipoEquipamiento Crear(string nombre, Categoria categoria, int duracionDias,
        string prefijo, int disponibles, int prestadas, int mantenimiento, int baja)
    {
        var tipo = new TipoEquipamiento
        {
            Nombre = nombre,
            Categoria = categoria,
            DuracionMaximaDias = duracionDias
        };

        var numero = 0;
        for (var i = 0; i < disponibles; i++) Agregar(tipo, prefijo, numero++, u => { });
        for (var i = 0; i < prestadas; i++) Agregar(tipo, prefijo, numero++, u => u.Prestar());
        for (var i = 0; i < mantenimiento; i++) Agregar(tipo, prefijo, numero++, u => u.EnviarAMantenimiento());
        for (var i = 0; i < baja; i++) Agregar(tipo, prefijo, numero++, u => u.DarDeBaja());

        return tipo;
    }

    private static void Agregar(TipoEquipamiento tipo, string prefijo, int numero, Action<UnidadFisica> estado)
    {
        var unidad = new UnidadFisica($"{prefijo}-{numero:D4}", "Depósito Central", null);
        estado(unidad);
        tipo.AgregarUnidadFisica(unidad);
    }
}
