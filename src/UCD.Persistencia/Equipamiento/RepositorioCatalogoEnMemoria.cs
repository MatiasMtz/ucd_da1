using UCD.Dominio.Equipamiento;

namespace UCD.Persistencia.Equipamiento;

public class RepositorioCatalogoEnMemoria : IRepositorioCatalogo
{
    private Catalogo catalogo = null!;

    public void Guardar(Catalogo catalogo) => this.catalogo = catalogo;

    public Catalogo Obtener() => this.catalogo;
}
