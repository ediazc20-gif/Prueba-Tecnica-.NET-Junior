using GestionVentasApp.DTO;
using GestionVentasApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace GestionVentasApp.Controllers
{
    [ApiController]
    [Route("api/asesores")]
    public class AsesoresController : ControllerBase
    {
        private readonly IAsesorService _service;

        public AsesoresController(IAsesorService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<List<AsesorListadoDto>>>> Listar()
        {
            var datos = await _service.ListarAsync();
            return Ok(ApiResponse<List<AsesorListadoDto>>.Ok(datos));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ApiResponse<AsesorListadoDto>>> Obtener(int id)
        {
            var asesor = await _service.ObtenerAsync(id);
            if (asesor is null)
                return NotFound(ApiResponse<AsesorListadoDto>.Error("El asesor no existe."));

            return Ok(ApiResponse<AsesorListadoDto>.Ok(asesor));
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<AsesorListadoDto>>> Crear([FromBody] AsesorDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<AsesorListadoDto>.Error(PrimerError()));

            var (exito, mensaje, data) = await _service.CrearAsync(dto);
            if (!exito)
                return BadRequest(ApiResponse<AsesorListadoDto>.Error(mensaje));

            return Ok(ApiResponse<AsesorListadoDto>.Ok(data!, mensaje));
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<ApiResponse<AsesorListadoDto>>> Actualizar(int id, [FromBody] AsesorDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<AsesorListadoDto>.Error(PrimerError()));

            var (exito, mensaje, data) = await _service.ActualizarAsync(id, dto);
            if (!exito)
                return BadRequest(ApiResponse<AsesorListadoDto>.Error(mensaje));

            return Ok(ApiResponse<AsesorListadoDto>.Ok(data!, mensaje));
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult<ApiResponse<object>>> Eliminar(int id)
        {
            var (exito, mensaje) = await _service.EliminarAsync(id);
            if (!exito)
                return BadRequest(ApiResponse<object>.Error(mensaje));

            return Ok(ApiResponse<object>.Ok(new { }, mensaje));
        }

        private string PrimerError() =>
            ModelState.Values.SelectMany(v => v.Errors).FirstOrDefault()?.ErrorMessage
            ?? "Datos inválidos.";
    }
}
