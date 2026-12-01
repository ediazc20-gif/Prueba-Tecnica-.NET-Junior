using System.ComponentModel.DataAnnotations;
using GestionVentasApp.Models;

namespace GestionVentasApp.DTO
{
    public class AsesorDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El código es obligatorio.")]
        [StringLength(20)]
        public string CodigoUnico { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(150)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        public NivelAsesor Nivel { get; set; }

        public int? JefeInmediatoId { get; set; }
    }

    public class AsesorListadoDto
    {
        public int Id { get; set; }
        public string CodigoUnico { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public NivelAsesor Nivel { get; set; }
        public int? JefeInmediatoId { get; set; }
        public string? JefeInmediatoNombre { get; set; }
    }
}
