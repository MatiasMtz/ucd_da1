using UCD.Dominio.Equipamiento;
using UCD.Dominio.Excepciones;

namespace UCD.Dominio.Devoluciones;

public class DetalleDevolucion
{
    public UnidadFisica Unidad { get; private set; }
    public CondicionDevolucion Condicion { get; private set; }
    public string? Observaciones { get; private set; }

    public DetalleDevolucion(UnidadFisica unidad, CondicionDevolucion condicion, string? observaciones)
    {
        ValidarUnidad(unidad);
        ValidarCondicion(condicion);
        Unidad = unidad;
        Condicion = condicion;
        Observaciones = observaciones;
    }

    public void AplicarCondicion()
    {
        Condicion.AplicarA(Unidad);
    }

    private void ValidarUnidad(UnidadFisica unidad)
    {
        if (unidad is null)
        {
            throw new UnidadFisicaNulaExcepcion("La devolución debe indicar la unidad devuelta");
        }
    }

    private void ValidarCondicion(CondicionDevolucion condicion)
    {
        if (condicion is null)
        {
            throw new CondicionDevolucionNulaExcepcion("La devolución debe indicar la condición de la unidad");
        }
    }
}
