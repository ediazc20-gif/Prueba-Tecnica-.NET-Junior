using GestionVentasApp.Data;
using GestionVentasApp.DTO;
using GestionVentasApp.Models;
using Microsoft.EntityFrameworkCore;

namespace GestionVentasApp.Services
{
    public class ClienteService : IClienteService
    {
        private readonly TestDbContext _context;

        public ClienteService(TestDbContext context)
        {
            _context = context;
        }

        public async Task<List<ClienteListadoDto>> ListarAsync()
        {
            return await _context.Clientes
                .Include(c => c.Asesor)
                .OrderBy(c => c.CodigoUnico)
                .Select(c => Proyectar(c))
                .ToListAsync();
        }

        public async Task<ClienteListadoDto?> ObtenerAsync(int id)
        {
            var cliente = await _context.Clientes
                .Include(c => c.Asesor)
                .FirstOrDefaultAsync(c => c.Id == id);

            return cliente is null ? null : Proyectar(cliente);
        }

        public async Task<(bool Exito, string Mensaje, ClienteListadoDto? Data)> CrearAsync(ClienteDto dto)
        {
            var error = await ValidarAsync(dto, idActual: null);
            if (error is not null)
                return (false, error, null);

            var cliente = new Cliente
            {
                CodigoUnico = dto.CodigoUnico.Trim(),
                Nombre = dto.Nombre.Trim(),
                Direccion = dto.Direccion.Trim(),
                Telefono = dto.Telefono.Trim(),
                Email = dto.Email.Trim(),
                AsesorId = dto.AsesorId
            };

            _context.Clientes.Add(cliente);
            await _context.SaveChangesAsync();

            var creado = await ObtenerAsync(cliente.Id);
            return (true, "Cliente creado correctamente.", creado);
        }

        public async Task<(bool Exito, string Mensaje, ClienteListadoDto? Data)> ActualizarAsync(int id, ClienteDto dto)
        {
            var cliente = await _context.Clientes.FirstOrDefaultAsync(c => c.Id == id);
            if (cliente is null)
                return (false, "El cliente no existe.", null);

            var error = await ValidarAsync(dto, idActual: id);
            if (error is not null)
                return (false, error, null);

            cliente.CodigoUnico = dto.CodigoUnico.Trim();
            cliente.Nombre = dto.Nombre.Trim();
            cliente.Direccion = dto.Direccion.Trim();
            cliente.Telefono = dto.Telefono.Trim();
            cliente.Email = dto.Email.Trim();
            cliente.AsesorId = dto.AsesorId;

            await _context.SaveChangesAsync();

            var actualizado = await ObtenerAsync(id);
            return (true, "Cliente actualizado correctamente.", actualizado);
        }

        public async Task<(bool Exito, string Mensaje)> EliminarAsync(int id)
        {
            var cliente = await _context.Clientes.FirstOrDefaultAsync(c => c.Id == id);
            if (cliente is null)
                return (false, "El cliente no existe.");

            _context.Clientes.Remove(cliente);
            await _context.SaveChangesAsync();
            return (true, "Cliente eliminado correctamente.");
        }

        public async Task<(bool Exito, string Mensaje, List<ClienteListadoDto>? Data)> ConsultarPorAsesorAsync(int asesorId)
        {
            var asesor = await _context.Asesores.FirstOrDefaultAsync(a => a.Id == asesorId);
            if (asesor is null)
                return (false, "El asesor no existe.", null);

            IQueryable<Cliente> query;

            if (asesor.Nivel == NivelAsesor.JefeDeGrupo)
            {
                // Jefe de grupo: clientes de los asesores a su cargo, más los
                // propios si el jefe también tuviera clientes vinculados directamente.
                query = _context.Clientes
                    .Include(c => c.Asesor)
                    .Where(c => c.AsesorId == asesorId ||
                                (c.Asesor != null && c.Asesor.JefeInmediatoId == asesorId));
            }
            else
            {
                query = _context.Clientes
                    .Include(c => c.Asesor)
                    .Where(c => c.AsesorId == asesorId);
            }

            var resultado = await query
                .OrderBy(c => c.CodigoUnico)
                .Select(c => Proyectar(c))
                .ToListAsync();

            return (true, "Operación exitosa.", resultado);
        }

        private async Task<string?> ValidarAsync(ClienteDto dto, int? idActual)
        {
            var codigoDuplicado = await _context.Clientes
                .AnyAsync(c => c.CodigoUnico == dto.CodigoUnico.Trim() && c.Id != (idActual ?? 0));
            if (codigoDuplicado)
                return $"Ya existe un cliente con el código '{dto.CodigoUnico}'.";

            if (dto.AsesorId.HasValue)
            {
                var existeAsesor = await _context.Asesores.AnyAsync(a => a.Id == dto.AsesorId.Value);
                if (!existeAsesor)
                    return "El asesor de ventas indicado no existe.";
            }

            return null;
        }

        private static ClienteListadoDto Proyectar(Cliente c) => new()
        {
            Id = c.Id,
            CodigoUnico = c.CodigoUnico,
            Nombre = c.Nombre,
            Direccion = c.Direccion,
            Telefono = c.Telefono,
            Email = c.Email,
            AsesorId = c.AsesorId,
            AsesorNombre = c.Asesor?.Nombre
        };
    }
}
