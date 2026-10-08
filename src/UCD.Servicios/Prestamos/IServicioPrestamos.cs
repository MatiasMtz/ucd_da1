using UCD.Dominio.Equipamiento;
using UCD.Dominio.Prestamos;
using UCD.Dominio.Usuarios;

namespace UCD.Servicios.Prestamos;

public interface IServicioPrestamos
{
    Prestamo Solicitar(Usuario solicitante, TipoEquipamiento tipoEquipamiento, int cantidad, DateTime fechaInicio);

    void Aprobar(Prestamo prestamo, Usuario resolutor);

    void Rechazar(Prestamo prestamo, Usuario resolutor, string motivo);

    void Entregar(Prestamo prestamo, Usuario funcionario);

    IReadOnlyList<Prestamo> ListarPendientesDeAprobacion(Usuario resolutor);

    IReadOnlyList<Prestamo> ListarParaEntregar(Usuario funcionario);

    IReadOnlyList<Prestamo> ListarDeSolicitante(Usuario solicitante);
}
