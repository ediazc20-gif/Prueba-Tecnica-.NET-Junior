using GestionVentasApp.DTO;

namespace GestionVentasApp.Services
{
    public interface IAsesorService
    {
        Task<List<AsesorListadoDto>> ListarAsync();
        Task<AsesorListadoDto?> ObtenerAsync(int id);
        Task<(bool Exito, string Mensaje, AsesorListadoDto? Data)> CrearAsync(AsesorDto dto);
        Task<(bool Exito, string Mensaje, AsesorListadoDto? Data)> ActualizarAsync(int id, AsesorDto dto);
        Task<(bool Exito, string Mensaje)> EliminarAsync(int id);
    }
}
