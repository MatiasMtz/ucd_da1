using UCD.Dominio.Equipamiento;

namespace UCD.Web.Datos;

public class DatosIniciales
{
    private const string NombreCatalogo = "Centro de Equipamiento · Campus Centro";
    private const string UbicacionInicial = "Depósito Central";

    private readonly IReadOnlyList<SemillaDeTipo> semillas =
    [
        new SemillaDeTipo
        {
            Nombre = "Notebook Lenovo ThinkPad T14", Categoria = Categoria.Computacion,
            DuracionMaximaDias = 7, Prefijo = "NTB", Disponibles = 11, EnMantenimiento = 1
        },
        new SemillaDeTipo
        {
            Nombre = "Proyector Epson PowerLite", Categoria = Categoria.Audiovisual,
            DuracionMaximaDias = 3, Prefijo = "PRY", Disponibles = 5, EnMantenimiento = 1,
            AprobacionPrevia = true
        },
        new SemillaDeTipo
        {
            Nombre = "Cámara digital Canon EOS", Categoria = Categoria.Audiovisual,
            DuracionMaximaDias = 5, Prefijo = "CAM", Disponibles = 3, EnMantenimiento = 1,
            AprobacionPrevia = true
        },
        new SemillaDeTipo
        {
            Nombre = "Kit de Arduino para robótica", Categoria = Categoria.Laboratorio,
            DuracionMaximaDias = 10, Prefijo = "ARD", Disponibles = 15
        },
        new SemillaDeTipo
        {
            Nombre = "Calculadora Casio fx-991", Categoria = Categoria.Accesorios,
            DuracionMaximaDias = 15, Prefijo = "CAL", Disponibles = 20, DadasDeBaja = 1
        },
        new SemillaDeTipo
        {
            Nombre = "Kit de sensores", Categoria = Categoria.Electronica,
            DuracionMaximaDias = 5, Prefijo = "SNS", Disponibles = 2, DadasDeBaja = 2,
        },
        new SemillaDeTipo
        {
            Nombre = "Router Cisco Linksys E1200", Categoria = Categoria.Electronica,
            DuracionMaximaDias = 7, Prefijo = "RTR", Disponibles = 2, DadasDeBaja = 2,
            Discontinuado = true
        }
    ];

    public Catalogo CrearCatalogo()
    {
        var catalogo = new Catalogo { Nombre = NombreCatalogo };

        foreach (var semilla in semillas)
        {
            catalogo.AgregarTipoEquipamiento(CrearTipoEquipamiento(semilla));
        }

        return catalogo;
    }

    private TipoEquipamiento CrearTipoEquipamiento(SemillaDeTipo semilla)
    {
        var tipoEquipamiento = new TipoEquipamiento
        {
            Nombre = semilla.Nombre,
            Categoria = semilla.Categoria,
            DuracionMaximaDias = semilla.DuracionMaximaDias,
            AprobacionPrevia = semilla.AprobacionPrevia
        };

        AgregarUnidades(tipoEquipamiento, semilla);

        if (semilla.Discontinuado)
        {
            tipoEquipamiento.Discontinuar();
        }

        return tipoEquipamiento;
    }

    private void AgregarUnidades(TipoEquipamiento tipoEquipamiento, SemillaDeTipo semilla)
    {
        var numero = 0;

        for (var creadas = 0; creadas < semilla.Disponibles; creadas++)
        {
            tipoEquipamiento.AgregarUnidadFisica(CrearUnidad(semilla.Prefijo, numero++));
        }

        for (var creadas = 0; creadas < semilla.EnMantenimiento; creadas++)
        {
            var unidad = CrearUnidad(semilla.Prefijo, numero++);
            unidad.EnviarAMantenimiento();
            tipoEquipamiento.AgregarUnidadFisica(unidad);
        }

        for (var creadas = 0; creadas < semilla.DadasDeBaja; creadas++)
        {
            var unidad = CrearUnidad(semilla.Prefijo, numero++);
            unidad.DarDeBaja();
            tipoEquipamiento.AgregarUnidadFisica(unidad);
        }
    }

    private UnidadFisica CrearUnidad(string prefijo, int numero)
    {
        return new UnidadFisica($"{prefijo}-{numero:D4}", UbicacionInicial, null);
    }

    private sealed class SemillaDeTipo
    {
        public required string Nombre { get; init; }
        public required Categoria Categoria { get; init; }
        public required int DuracionMaximaDias { get; init; }
        public required string Prefijo { get; init; }
        public required int Disponibles { get; init; }
        public int EnMantenimiento { get; init; }
        public int DadasDeBaja { get; init; }
        public bool Discontinuado { get; init; }
        public bool AprobacionPrevia { get; init; }
    }
}
