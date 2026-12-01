using GestionVentasApp.DTO;
using GestionVentasApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace GestionVentasApp.Controllers
{
    [ApiController]
    [Route("api/clientes")]
    public class ClientesController : ControllerBase
    {
        private readonly IClienteService _service;

        public ClientesController(IClienteService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<List<ClienteListadoDto>>>> Listar()
        {
            var datos = await _service.ListarAsync();
            return Ok(ApiResponse<List<ClienteListadoDto>>.Ok(datos));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ApiResponse<ClienteListadoDto>>> Obtener(int id)
        {
            var cliente = await _service.ObtenerAsync(id);
            if (cliente is null)
                return NotFound(ApiResponse<ClienteListadoDto>.Error("El cliente no existe."));

            return Ok(ApiResponse<ClienteListadoDto>.Ok(cliente));
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<ClienteListadoDto>>> Crear([FromBody] ClienteDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<ClienteListadoDto>.Error(PrimerError()));

            var (exito, mensaje, data) = await _service.CrearAsync(dto);
            if (!exito)
                return BadRequest(ApiResponse<ClienteListadoDto>.Error(mensaje));

            return Ok(ApiResponse<ClienteListadoDto>.Ok(data!, mensaje));
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<ApiResponse<ClienteListadoDto>>> Actualizar(int id, [FromBody] ClienteDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<ClienteListadoDto>.Error(PrimerError()));

            var (exito, mensaje, data) = await _service.ActualizarAsync(id, dto);
            if (!exito)
                return BadRequest(ApiResponse<ClienteListadoDto>.Error(mensaje));

            return Ok(ApiResponse<ClienteListadoDto>.Ok(data!, mensaje));
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult<ApiResponse<object>>> Eliminar(int id)
        {
            var (exito, mensaje) = await _service.EliminarAsync(id);
            if (!exito)
                return BadRequest(ApiResponse<object>.Error(mensaje));

            return Ok(ApiResponse<object>.Ok(new { }, mensaje));
        }

        [HttpGet("por-asesor/{asesorId:int}")]
        public async Task<ActionResult<ApiResponse<List<ClienteListadoDto>>>> ConsultarPorAsesor(int asesorId)
        {
            var (exito, mensaje, data) = await _service.ConsultarPorAsesorAsync(asesorId);
            if (!exito)
                return BadRequest(ApiResponse<List<ClienteListadoDto>>.Error(mensaje));

            return Ok(ApiResponse<List<ClienteListadoDto>>.Ok(data!));
        }

        private string PrimerError() =>
            ModelState.Values.SelectMany(v => v.Errors).FirstOrDefault()?.ErrorMessage
            ?? "Datos inválidos.";
    }
}
