using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionAlmacenDLola.Models
{
    public class Proveedor
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdProveedor { get; set; }

        [Required(ErrorMessage = "La razón social es obligatoria")]
        [StringLength(150)]
        [Display(Name = "Razón Social")]
        public string RazonSocial { get; set; } = null!;

        [StringLength(200)]
        [Display(Name = "Dirección")]
        public string? Direccion { get; set; }

        [StringLength(20)]
        [Display(Name = "Teléfono")]
        public string? Telefono { get; set; }

        [Display(Name = "Estado")]
        public bool Estado { get; set; } = true;

        public ICollection<IngresoMaterial> IngresosMaterial { get; set; } = new List<IngresoMaterial>();
    }
}