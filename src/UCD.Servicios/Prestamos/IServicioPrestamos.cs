using UCD.Dominio.Equipamiento;
using UCD.Dominio.Prestamos;
using UCD.Dominio.Usuarios;

namespace UCD.Servicios.Prestamos;

public interface IServicioPrestamos
{
    Prestamo Solicitar(Usuario solicitante, TipoEquipamiento tipoEquipamiento, int cantidad);

    void Aprobar(Prestamo prestamo, Usuario resolutor);

    void Rechazar(Prestamo prestamo, Usuario resolutor, string motivo);

    IReadOnlyList<Prestamo> ListarPendientesDeAprobacion(Usuario resolutor);

    IReadOnlyList<Prestamo> ListarDeSolicitante(Usuario solicitante);

    int ContarPrestamosVigentes(Usuario solicitante);

    int ContarUnidadesVigentes(Usuario solicitante, Catalogo? catalogo);
}
