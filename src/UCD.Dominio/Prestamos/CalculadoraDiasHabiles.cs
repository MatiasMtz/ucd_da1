namespace UCD.Dominio.Prestamos;

public static class CalculadoraDiasHabiles
{
    public static DateTime SumarDiasHabiles(DateTime fechaInicio, int dias)
    {
        return fechaInicio.Date.AddDays(dias);
    }
}
