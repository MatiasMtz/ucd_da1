using UCD.Dominio.Equipamiento;
using UCD.Dominio.Usuarios;

namespace UCD.Servicios.Equipamiento;

public interface IServicioEquipamiento
{
    void CambiarNombreCatalogo(Usuario solicitante, string nombre);
}
