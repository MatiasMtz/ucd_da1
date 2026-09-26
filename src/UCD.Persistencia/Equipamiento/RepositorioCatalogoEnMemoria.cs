using UCD.Dominio.Equipamiento;

namespace UCD.Persistencia.Equipamiento;

public class RepositorioCatalogoEnMemoria : IRepositorioCatalogo
{
    private Catalogo catalogo;

    public RepositorioCatalogoEnMemoria(Catalogo catalogoInicial)
    {
        ArgumentNullException.ThrowIfNull(catalogoInicial);
        catalogo = catalogoInicial;
    }

    public void Guardar(Catalogo catalogo) => this.catalogo = catalogo;

    public Catalogo Obtener() => this.catalogo;
}
