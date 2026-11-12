using System.Globalization;
using UCD.Dominio.Prestamos;

namespace UCD.Dominio.Notificaciones;

public class NotificacionVencimiento : Notificacion
{
    private const string FormatoFecha = "dd/MM/yyyy";

    public override string Mensaje =>
        $"Tu préstamo de {Prestamo.TipoEquipamiento.Nombre} venció el " +
        $"{Prestamo.FechaEsperadaDevolucion.ToString(FormatoFecha, CultureInfo.InvariantCulture)} y no fue devuelto";

    private NotificacionVencimiento()
    {
    }

    public NotificacionVencimiento(DateTime fechaHora, Prestamo prestamo) : base(fechaHora, prestamo)
    {
    }
}
