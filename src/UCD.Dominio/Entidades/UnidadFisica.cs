namespace UCD.Dominio.Entidades;

public class UnidadFisica
{
    public string Identificacion { get; private set; }
    public string Ubicacion { get; private set; }
    public string? NumeroSerie { get; private set; }

    public UnidadFisica(string identificacion, string ubicacion, string? numeroSerie)
    {
        Identificacion = identificacion;
        Ubicacion = ubicacion;
        NumeroSerie = numeroSerie;
    }
}
