using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionVentasApp.Models
{
    public class Asesor
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El código es obligatorio.")]
        [StringLength(20)]
        [Display(Name = "Código único")]
        public string CodigoUnico { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(150)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Nivel")]
        public NivelAsesor Nivel { get; set; }

        // Código del asesor Nivel 1 al que reporta. Solo aplica a asesores Nivel 2.
        [Display(Name = "Jefe inmediato")]
        public int? JefeInmediatoId { get; set; }

        [ForeignKey(nameof(JefeInmediatoId))]
        public Asesor? JefeInmediato { get; set; }

        public ICollection<Asesor> Subordinados { get; set; } = new List<Asesor>();

        public ICollection<Cliente> Clientes { get; set; } = new List<Cliente>();

        // Borrado lógico: "Eliminar" marca Activo=false en vez de borrar la fila.
        public bool Activo { get; set; } = true;
    }
}
