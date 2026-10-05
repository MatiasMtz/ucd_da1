namespace UCD.Dominio.Prestamos;

public class CalculadoraDiasHabiles
{
    private readonly List<DateTime> feriados;

    public CalculadoraDiasHabiles() : this([])
    {
    }

    public CalculadoraDiasHabiles(IEnumerable<DateTime> feriados)
    {
        this.feriados = feriados.Select(feriado => feriado.Date).ToList();
    }

    public DateTime SumarDiasHabiles(DateTime fechaInicio, int dias)
    {
        var fecha = fechaInicio.Date;
        var diasSumados = 0;

        while (diasSumados < dias)
        {
            fecha = fecha.AddDays(1);

            if (EsDiaHabil(fecha))
            {
                diasSumados++;
            }
        }

        return fecha;
    }

    private bool EsDiaHabil(DateTime fecha)
    {
        return fecha.DayOfWeek != DayOfWeek.Saturday
            && fecha.DayOfWeek != DayOfWeek.Sunday
            && !EsFeriado(fecha);
    }

    private bool EsFeriado(DateTime fecha)
    {
        return feriados.Any(feriado => feriado.Month == fecha.Month && feriado.Day == fecha.Day);
    }
}
