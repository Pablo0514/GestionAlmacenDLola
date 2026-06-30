using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionAlmacenDLola.Models
{
    public class IngresoMaterial
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdIngreso { get; set; }

        [Display(Name = "Fecha de Ingreso")]
        public DateTime FechaIngreso { get; set; } = DateTime.Now;

        [Display(Name = "Cantidad Total")]
        public int CantidadTotal { get; set; }

        [StringLength(300)]
        [Display(Name = "Observación")]
        public string? Observacion { get; set; }

        [Required]
        [Display(Name = "Proveedor")]
        public int IdProveedor { get; set; }

        [Required]
        [Display(Name = "Usuario")]
        public int IdUsuario { get; set; }

        [ForeignKey("IdProveedor")]
        public Proveedor? Proveedor { get; set; }

        [ForeignKey("IdUsuario")]
        public Usuario? Usuario { get; set; }

        public ICollection<DetalleIngreso> DetallesIngreso { get; set; } = new List<DetalleIngreso>();
    }
}