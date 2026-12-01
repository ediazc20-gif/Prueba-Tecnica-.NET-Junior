using GestionVentasApp.DTO;

namespace GestionVentasApp.Services
{
    public interface IClienteService
    {
        Task<List<ClienteListadoDto>> ListarAsync();
        Task<ClienteListadoDto?> ObtenerAsync(int id);
        Task<(bool Exito, string Mensaje, ClienteListadoDto? Data)> CrearAsync(ClienteDto dto);
        Task<(bool Exito, string Mensaje, ClienteListadoDto? Data)> ActualizarAsync(int id, ClienteDto dto);
        Task<(bool Exito, string Mensaje)> EliminarAsync(int id);

        // Consulta jerárquica: si el asesor es Nivel 1 (jefe de grupo), devuelve
        // los clientes de todos los asesores a su cargo (y los propios, si tuviera).
        Task<(bool Exito, string Mensaje, List<ClienteListadoDto>? Data)> ConsultarPorAsesorAsync(int asesorId);
    }
}
