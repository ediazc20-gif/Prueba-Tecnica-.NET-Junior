using GestionVentasApp.Data;
using GestionVentasApp.DTO;
using GestionVentasApp.Models;
using Microsoft.EntityFrameworkCore;

namespace GestionVentasApp.Services
{
    // Reglas de negocio de Asesores: código único y "el jefe inmediato debe ser
    // un asesor Nivel 1" (los Nivel 1 no tienen jefe inmediato en este modelo).
    public class AsesorService : IAsesorService
    {
        private readonly TestDbContext _context;

        public AsesorService(TestDbContext context)
        {
            _context = context;
        }

        public async Task<List<AsesorListadoDto>> ListarAsync()
        {
            return await _context.Asesores
                .Include(a => a.JefeInmediato)
                .OrderBy(a => a.CodigoUnico)
                .Select(a => Proyectar(a))
                .ToListAsync();
        }

        public async Task<AsesorListadoDto?> ObtenerAsync(int id)
        {
            var asesor = await _context.Asesores
                .Include(a => a.JefeInmediato)
                .FirstOrDefaultAsync(a => a.Id == id);

            return asesor is null ? null : Proyectar(asesor);
        }

        public async Task<(bool Exito, string Mensaje, AsesorListadoDto? Data)> CrearAsync(AsesorDto dto)
        {
            var error = await ValidarAsync(dto, idActual: null);
            if (error is not null)
                return (false, error, null);

            var asesor = new Asesor
            {
                CodigoUnico = dto.CodigoUnico.Trim(),
                Nombre = dto.Nombre.Trim(),
                Nivel = dto.Nivel,
                JefeInmediatoId = dto.Nivel == NivelAsesor.JefeDeGrupo ? null : dto.JefeInmediatoId
            };

            _context.Asesores.Add(asesor);
            await _context.SaveChangesAsync();

            var creado = await ObtenerAsync(asesor.Id);
            return (true, "Asesor creado correctamente.", creado);
        }

        public async Task<(bool Exito, string Mensaje, AsesorListadoDto? Data)> ActualizarAsync(int id, AsesorDto dto)
        {
            var asesor = await _context.Asesores.FirstOrDefaultAsync(a => a.Id == id);
            if (asesor is null)
                return (false, "El asesor no existe.", null);

            var error = await ValidarAsync(dto, idActual: id);
            if (error is not null)
                return (false, error, null);

            asesor.CodigoUnico = dto.CodigoUnico.Trim();
            asesor.Nombre = dto.Nombre.Trim();
            asesor.Nivel = dto.Nivel;
            asesor.JefeInmediatoId = dto.Nivel == NivelAsesor.JefeDeGrupo ? null : dto.JefeInmediatoId;

            await _context.SaveChangesAsync();

            var actualizado = await ObtenerAsync(id);
            return (true, "Asesor actualizado correctamente.", actualizado);
        }

        public async Task<(bool Exito, string Mensaje)> EliminarAsync(int id)
        {
            var asesor = await _context.Asesores.FirstOrDefaultAsync(a => a.Id == id);
            if (asesor is null)
                return (false, "El asesor no existe.");

            var tieneSubordinados = await _context.Asesores.AnyAsync(a => a.JefeInmediatoId == id);
            if (tieneSubordinados)
                return (false, "No se puede eliminar: tiene asesores a su cargo. Reasigne primero su jefatura.");

            var tieneClientes = await _context.Clientes.AnyAsync(c => c.AsesorId == id);
            if (tieneClientes)
                return (false, "No se puede eliminar: tiene clientes vinculados. Reasigne primero sus clientes.");

            _context.Asesores.Remove(asesor);
            await _context.SaveChangesAsync();
            return (true, "Asesor eliminado correctamente.");
        }

        private async Task<string?> ValidarAsync(AsesorDto dto, int? idActual)
        {
            var codigoDuplicado = await _context.Asesores
                .AnyAsync(a => a.CodigoUnico == dto.CodigoUnico.Trim() && a.Id != (idActual ?? 0));
            if (codigoDuplicado)
                return $"Ya existe un asesor con el código '{dto.CodigoUnico}'.";

            if (dto.Nivel == NivelAsesor.JefeDeGrupo)
            {
                if (dto.JefeInmediatoId.HasValue)
                    return "Un asesor Nivel 1 (Jefe de Grupo) no puede tener jefe inmediato.";
            }
            else if (dto.JefeInmediatoId.HasValue)
            {
                var jefe = await _context.Asesores.FirstOrDefaultAsync(a => a.Id == dto.JefeInmediatoId.Value);
                if (jefe is null)
                    return "El jefe inmediato indicado no existe.";

                if (jefe.Nivel != NivelAsesor.JefeDeGrupo)
                    return "El jefe inmediato debe ser un asesor de Nivel 1 (Jefe de Grupo).";

                if (idActual.HasValue && jefe.Id == idActual.Value)
                    return "Un asesor no puede ser su propio jefe inmediato.";
            }

            return null;
        }

        private static AsesorListadoDto Proyectar(Asesor a) => new()
        {
            Id = a.Id,
            CodigoUnico = a.CodigoUnico,
            Nombre = a.Nombre,
            Nivel = a.Nivel,
            JefeInmediatoId = a.JefeInmediatoId,
            JefeInmediatoNombre = a.JefeInmediato?.Nombre
        };
    }
}
