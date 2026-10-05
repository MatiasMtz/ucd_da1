namespace UCD.Dominio.Prestamos;

public class CalculadoraDiasHabiles
{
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
        return fecha.DayOfWeek != DayOfWeek.Saturday && fecha.DayOfWeek != DayOfWeek.Sunday;
    }
}
