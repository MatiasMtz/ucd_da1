using UCD.Dominio.Equipamiento;
using UCD.Dominio.Prestamos;
using UCD.Dominio.Usuarios;
using UCD.Dominio.Usuarios.Tipos;

namespace UCD.Dominio.Tests.Historial;

public static class PrestamoDePrueba
{
    public static Prestamo Crear()
    {
        var solicitante = new Usuario("12345672", "Juan", "Pérez", "juan@ucd.edu.uy", "Clave1234");
        solicitante.CambiarTipo(new Estudiante());
        var tipoEquipamiento = new TipoEquipamiento
        {
            Nombre = "Notebook",
            DuracionMaximaDias = 5,
            Categoria = Categoria.Computacion
        };

        return new Prestamo(solicitante, tipoEquipamiento, 1, new DateTime(2026, 10, 1),
            new CalculadoraDiasHabiles([]));
    }
}
