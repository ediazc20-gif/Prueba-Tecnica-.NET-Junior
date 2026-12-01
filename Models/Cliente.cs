using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionVentasApp.Models
{
    public class Cliente
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El código es obligatorio.")]
        [StringLength(20)]
        [Display(Name = "Código único")]
        public string CodigoUnico { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(150)]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "La dirección es obligatoria.")]
        [StringLength(250)]
        public string Direccion { get; set; } = string.Empty;

        [Required(ErrorMessage = "El teléfono es obligatorio.")]
        [StringLength(30)]
        [Display(Name = "Teléfono")]
        public string Telefono { get; set; } = string.Empty;

        [Required(ErrorMessage = "El correo es obligatorio.")]
        [EmailAddress(ErrorMessage = "El correo no tiene un formato válido.")]
        [StringLength(150)]
        public string Email { get; set; } = string.Empty;

        // Asesor de ventas al que está vinculado el cliente.
        [Display(Name = "Asesor de ventas")]
        public int? AsesorId { get; set; }

        [ForeignKey(nameof(AsesorId))]
        public Asesor? Asesor { get; set; }

        // Borrado lógico: "Eliminar" marca Activo=false en vez de borrar la fila.
        public bool Activo { get; set; } = true;
    }
}
