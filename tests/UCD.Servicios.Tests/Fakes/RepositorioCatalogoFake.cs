using UCD.Dominio.Equipamiento;

namespace UCD.Servicios.Tests.Fakes;

internal class RepositorioCatalogoFake : IRepositorioCatalogo
{
    private const string NombreCatalogo = "Equipamiento UCD";

    private Catalogo catalogo = new() { Nombre = NombreCatalogo };

    public void Guardar(Catalogo catalogo)
    {
        this.catalogo = catalogo;
    }

    public Catalogo Obtener()
    {
        return catalogo;
    }
}
