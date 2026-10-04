using UCD.Dominio.Equipamiento;
using UCD.Dominio.Usuarios;
using UCD.Dominio.Usuarios.Tipos;
using UCD.Servicios.Equipamiento;
using UCD.Servicios.Excepciones;
using UCD.Servicios.Tests.Fakes;

namespace UCD.Servicios.Tests.Equipamiento;

[TestClass]
public class ServicioConsultaInventarioTest
{
    private const int SinUnidades = 0;
    private const int CantidadDisponibles = 4;
    private const int DuracionMaximaValida = 5;
    private const string NombreTipoEquipamiento = "Equipamiento UCD";
    private const string UbicacionValida = "Depósito Central";
    private const string PrefijoDisponibles = "DIS";

    private const string DniValido = "12345672";
    private const string NombreValido = "Juan";
    private const string ApellidoValido = "Pérez";
    private const string EmailValido = "juan@ucd.edu.uy";
    private const string ContraseñaValida = "Clave1234";

    private static TipoEquipamiento CrearTipoEquipamientoDe(Categoria categoria)
    {
        return new TipoEquipamiento
        {
            Nombre = NombreTipoEquipamiento,
            Categoria = categoria,
            DuracionMaximaDias = DuracionMaximaValida
        };
    }

    private static UnidadFisica CrearUnidadFisicaValida(string identificacion)
    {
        return new UnidadFisica(identificacion, UbicacionValida, null);
    }

    private static TipoEquipamiento CrearTipoEquipamientoCon(int unidadesDisponibles)
    {
        var tipoEquipamiento = CrearTipoEquipamientoDe(Categoria.Computacion);
        for (var numero = 0; numero < unidadesDisponibles; numero++)
        {
            tipoEquipamiento.AgregarUnidadFisica(CrearUnidadFisicaValida($"{PrefijoDisponibles}-{numero:D4}"));
        }

        return tipoEquipamiento;
    }

    private static Usuario CrearUsuarioConPermisoDeInventario()
    {
        var usuario = new Usuario(DniValido, NombreValido, ApellidoValido, EmailValido, ContraseñaValida);
        usuario.CambiarTipo(new Supervisor());
        return usuario;
    }

    private static ServicioConsultaInventario CrearServicio()
    {
        return new ServicioConsultaInventario(new RepositorioCatalogoFake());
    }

    [TestMethod]
    public void Constructor_RepositorioNulo_LanzaRepositorioNuloExcepcion()
    {
        Assert.ThrowsExactly<RepositorioNuloExcepcion>(() => new ServicioConsultaInventario(null!));
    }

    [TestMethod]
    public void ConsultarPorTipo_TipoSinUnidades_DevuelveCeroDisponibles()
    {
        var servicioConsultaInventario = CrearServicio();
        var tipoSinUnidades = CrearTipoEquipamientoDe(Categoria.Computacion);
        var usuario = CrearUsuarioConPermisoDeInventario();

        var inventario = servicioConsultaInventario.ConsultarPorTipo(usuario, tipoSinUnidades);

        Assert.AreEqual(SinUnidades, inventario.Disponibles);
    }

    [TestMethod]
    public void ConsultarPorTipo_TipoConUnidadesDisponibles_DevuelveLaCantidadDeDisponibles()
    {
        var servicioConsultaInventario = CrearServicio();
        var tipoConDisponibles = CrearTipoEquipamientoCon(CantidadDisponibles);
        var usuario = CrearUsuarioConPermisoDeInventario();

        var inventario = servicioConsultaInventario.ConsultarPorTipo(usuario, tipoConDisponibles);

        Assert.AreEqual(CantidadDisponibles, inventario.Disponibles);
    }
}
