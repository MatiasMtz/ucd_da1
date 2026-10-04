namespace UCD.Dominio.Prestamos;

public static class CalculadoraDiasHabiles
{
    public static DateTime SumarDiasHabiles(DateTime fechaInicio, int dias)
    {
        var fecha = fechaInicio.Date;
        var diasSumados = 0;

        while (diasSumados < dias)
        {
            fecha = fecha.AddDays(1);

            if (fecha.DayOfWeek != DayOfWeek.Saturday && fecha.DayOfWeek != DayOfWeek.Sunday)
            {
                diasSumados++;
            }
        }

        return fecha;
    }
}
